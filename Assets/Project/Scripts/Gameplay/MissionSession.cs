using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MestreDoPC
{
    public class MissionSession : Singleton<MissionSession>
    {
        public static EvaluationResult LastResult { get; set; }
        public static event Action<EvaluationResult> OnResultReady; 

        [SerializeField] private MissionCatalogSO catalog;
        [SerializeField] private MissionDataSO fallbackMission;

        public MissionDataSO Mission { get; private set; }
        public float Elapsed { get; private set; }
        public bool Finished { get; private set; }

        public float TimeRemaining => Mission != null && Mission.timeLimitSeconds > 0
            ? Mathf.Max(0f, Mission.timeLimitSeconds - Elapsed) : -1f;

        private void Start()
        {
            var gm = GameManager.Instance;
            GameMode mode = gm != null ? gm.CurrentMode : GameMode.Assembly;
            Difficulty diff = gm != null ? gm.CurrentDifficulty : Difficulty.Easy;

            Mission = catalog != null ? catalog.Pick(mode, diff) : null;
            if (Mission == null)
            {
                Debug.LogWarning($"Nenhuma missão para {mode}/{diff}; usando a missão padrão.");
                Mission = fallbackMission;
            }
            if (Mission == null)
            {
                Debug.LogError("MissionSession sem missão: preencha o catálogo ou a missão padrão.");
                enabled = false;
                return;
            }

            BudgetManager.Instance.Begin(Mission.budget);
        }

        private void Update()
        {
            if (Finished || WorkshopFlow.InBriefing) return;   // o relógio só corre depois de aceitar a encomenda
            Elapsed += Time.deltaTime;
            if (Mission.timeLimitSeconds > 0 && Elapsed >= Mission.timeLimitSeconds) Finish(true);
        }

        public void OnFinishPressed()
        {
            if (Finished) return;

            var missing = CompatibilityChecker.MissingParts(BuildManager.Instance.Build);
            // No inicial o jogo avisa o que falta; nos outros níveis o PC não liga e a missão falha.
            if (missing.Length > 0 && DifficultyRules.BlockIncompleteBoot)
            {
                AudioManager.Play(Sfx.Error);
                if (WorkshopHUD.Instance != null)
                    WorkshopHUD.Instance.ShowMessage("Ainda faltam peças: " + string.Join(", ", missing));
                return;
            }
            Finish(false);
        }

        private void Finish(bool timedOut)
        {
            Finished = true;

            LastResult = ScoreCalculator.Calculate(
                Mission, BuildManager.Instance.Build, BuildManager.Instance.Report,
                BudgetManager.Instance.Spent, Elapsed, BuildManager.Instance.WrongAttempts);
            LastResult.timedOut = timedOut;
            if (timedOut) LastResult.Fail();   // tempo esgotado é sempre falha, mesmo com o PC completo
            OnResultReady?.Invoke(LastResult);
            bool powersOn = LastResult.bootable && !timedOut;   // liga mesmo quando não atende ao pedido do cliente
            AudioManager.Play(powersOn ? Sfx.PowerOn : Sfx.PowerFail);

            if (SaveManager.Instance != null && LastResult.success)
            {
                LastResult.isNewRecord = SaveManager.Instance.AddRecord(new RecordEntry
                {
                    mode = Mission.mode.ToString(),
                    difficulty = Mission.difficulty.ToString(),
                    missionId = Mission.id,
                    score = LastResult.Total,
                    timeSeconds = Elapsed,
                    budgetSpent = BudgetManager.Instance.Spent,
                    date = DateTime.Now.ToString("yyyy-MM-dd")
                });
                // Contra a IA, ligar o PC não basta: a missão só conta como concluída se o jogador vencer.
                if (Mission.mode != GameMode.AIChallenge || LastResult.outcome > 0)
                    LastResult.unlockedLevel = LevelProgress.Complete(Mission.mode, Mission.difficulty, Mission.id);
            }

            PowerSequence.Play(powersOn, OpenResult);
        }

        private static void OpenResult()
        {
            if (SceneLoader.Instance != null) SceneLoader.Instance.Load(SceneNames.Evaluation);
            else SceneManager.LoadScene(SceneNames.Evaluation);
        }
    }
}

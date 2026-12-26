using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Menu principal: Jogar > modo > dificuldade > nível > cena do modo.
    // Os nomes dos métodos e dos campos serializados são os mesmos da versão anterior,
    // então os OnClick e as referências do Inspector continuam valendo.
    public class MainMenuController : MonoBehaviour
    {
        [Header("Painéis")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject modePanel;
        [SerializeField] private GameObject difficultyPanel;
        [SerializeField] private LevelSelectPanel levelPanel;
        [SerializeField] private GameObject quitButton;

        [Header("Opcional: textos do painel de dificuldade que mudam conforme o modo")]
        [SerializeField] private TMP_Text difficultyTitle;                              // título do painel
        [SerializeField] private TMP_Text[] difficultyLabels = new TMP_Text[3];         // texto dos 3 botões, na ordem Fácil/Médio/Difícil

        [Header("Níveis bloqueados")]
        [SerializeField] private Button[] difficultyButtons = new Button[3];            // na ordem Fácil/Médio/Difícil
        [SerializeField] private TMP_Text unlockHint;                                   // o que falta para abrir o próximo nível

        [Header("História")]
        [SerializeField] private SlidesPanel storyPanel;
        [SerializeField] private StoryDataSO story;

        private static readonly Color LockedText = new Color(0.45f, 0.45f, 0.48f);
        private Color labelColor;

        // Pedido pela tela de resultado: o menu abre direto na seleção de níveis.
        public static bool OpenLevelSelect { get; set; }
        // Pedido pelas Opções: o menu abre contando a história de novo.
        public static bool ReplayStory { get; set; }

        private void Start()
        {
            // Menu aberto sem passar pela Boot: não existe GameManager nem SceneLoader e a escolha do jogador
            // se perderia. Vai para a Boot, que carrega o menu de novo já com tudo inicializado.
            if (GameManager.Instance == null &&
                SceneManager.GetActiveScene().name != SceneNames.Boot &&
                Application.CanStreamedLevelBeLoaded(SceneNames.Boot))
            {
                Debug.LogWarning("[Menu] Aberto fora da Boot (sem GameManager): carregando a Boot primeiro.");
                SceneManager.LoadScene(SceneNames.Boot);
                return;
            }

            if (OpenLevelSelect && GameManager.Instance != null) ShowLevels();
            else ShowMain();
            OpenLevelSelect = false;
            ShowPendingStory();
#if UNITY_WEBGL && !UNITY_EDITOR
            // Application.Quit() não faz nada no navegador: esconda o botão.
            if (quitButton != null) quitButton.SetActive(false);
#endif
        }

        // ---------------------------------------------------------------- painéis

        private void Show(GameObject panel)
        {
            if (mainPanel != null) mainPanel.SetActive(panel == mainPanel);
            if (modePanel != null) modePanel.SetActive(panel == modePanel);
            if (difficultyPanel != null) difficultyPanel.SetActive(panel == difficultyPanel);
            if (levelPanel != null) levelPanel.gameObject.SetActive(panel == levelPanel.gameObject);
        }

        public void ShowMain() => Show(mainPanel);
        public void ShowModes() => Show(modePanel);

        // Botão Jogar: na primeira vez, conta a história antes da seleção de modo.
        public void OnPlay()
        {
            var save = SaveManager.Instance;
            if (save == null || save.Data.storySeen) { ShowModes(); return; }
            storyPanel.Show(story.opening, "Começar", () =>
            {
                save.Data.storySeen = true;
                save.Save();
                ShowModes();
            });
        }

        private void ShowPendingStory()
        {
            var save = SaveManager.Instance;
            if (save == null) return;

            if (ReplayStory)
            {
                ReplayStory = false;
                var pages = new List<Slide>(story.opening);
                if (save.Data.endingSeen) pages.AddRange(story.ending);
                storyPanel.Show(pages, "Fechar");
            }
            else if (!save.Data.endingSeen && LevelProgress.IsMaster)
            {
                save.Data.endingSeen = true;
                save.Save();
                storyPanel.Show(story.ending, "Continuar");
            }
        }

        // Voltar da seleção de níveis.
        public void ShowDifficulties() => ShowDifficultyFor(GameManager.Instance.CurrentMode);

        private void ShowLevels()
        {
            var gm = GameManager.Instance;
            Show(levelPanel.gameObject);
            levelPanel.Show(gm.CurrentMode, gm.CurrentDifficulty, StartLevel);
        }

        private void ShowDifficultyFor(GameMode mode)
        {
            string title;
            switch (mode)
            {
                case GameMode.AIChallenge: title = "Escolha o rival"; break;
                case GameMode.Maintenance: title = "Manutenção: escolha o nível"; break;
                default:                   title = "Montagem: escolha o nível"; break;
            }

            if (difficultyTitle != null) difficultyTitle.text = title;
            if (labelColor.a == 0f) labelColor = difficultyLabels[0].color;
            for (int i = 0; i < difficultyLabels.Length && i < 3; i++)
            {
                bool open = LevelProgress.IsUnlocked(mode, (Difficulty)i);
                difficultyLabels[i].text = DifficultyNames.Of(mode, (Difficulty)i) + (open ? "" : mode == GameMode.AIChallenge ? " (bloqueada)" : " (bloqueado)");
                difficultyLabels[i].color = open ? labelColor : LockedText;
                difficultyButtons[i].interactable = open;
            }
            unlockHint.text = LevelProgress.Hint(mode);

            Show(difficultyPanel);
        }

        // ---------------------------------------------------------------- escolhas

        // OnClick (Static Parameters): 0 = Montagem, 1 = Contra a IA, 2 = Manutenção, 3 = Manual de Peças
        public void OnModeSelected(int mode)
        {
            if (mode < 0 || mode > (int)GameMode.PartsManual)
            {
                Debug.LogError($"[Menu] Modo inválido: {mode}. Use 0 (Montagem), 1 (Contra a IA), 2 (Manutenção) ou 3 (Manual).");
                return;
            }

            var gm = RequireGameManager();
            if (gm == null) return;

            gm.CurrentMode = (GameMode)mode;

            // O Manual não tem dificuldade: vai direto.
            if (gm.CurrentMode == GameMode.PartsManual)
            {
                GoTo(SceneNames.ForMode(gm.CurrentMode));
                return;
            }

            ShowDifficultyFor(gm.CurrentMode);
        }

        // OnClick (Static Parameters): 0 = Fácil, 1 = Médio, 2 = Difícil
        public void OnDifficultySelected(int difficulty)
        {
            var gm = RequireGameManager();
            if (gm == null) return;

            var chosen = (Difficulty)Mathf.Clamp(difficulty, 0, 2);
            if (!LevelProgress.IsUnlocked(gm.CurrentMode, chosen)) return;
            gm.CurrentDifficulty = chosen;
            ShowLevels();
        }

        private void StartLevel(string missionId)
        {
            var gm = GameManager.Instance;
            MissionPicker.SelectedId = missionId;
            gm.SetState(GameState.Playing);

            // Cada modo tem a sua cena: Montagem -> Workshop, Contra a IA -> arena da IA, Manutenção -> arena de manutenção.
            string scene = SceneNames.ForMode(gm.CurrentMode);
            Debug.Log($"[Menu] Modo {gm.CurrentMode}, dificuldade {gm.CurrentDifficulty}, missão {missionId} -> cena {scene}");
            GoTo(scene);
        }

        public void OnPartsManual()
        {
            if (GameManager.Instance != null) GameManager.Instance.CurrentMode = GameMode.PartsManual;
            GoTo(SceneNames.PartsManual);
        }

        public void OnRecords() => GoTo(SceneNames.Records);
        public void OnOptions() => GoTo(SceneNames.Options);
        public void OnQuit() => Application.Quit();

        // ---------------------------------------------------------------- apoio

        private static GameManager RequireGameManager()
        {
            if (GameManager.Instance != null) return GameManager.Instance;

            Debug.LogError("[Menu] Não existe GameManager: o menu precisa ser aberto pela cena 00_Boot.");
            return null;
        }

        // Troca de cena avisando no Console quando a cena não está no Build Settings
        // (sem isso, o botão parece "não fazer nada").
        private static void GoTo(string scene)
        {
            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                Debug.LogError($"[Menu] A cena '{scene}' não está no Build Settings (File > Build Settings > adicione a cena).");
                return;
            }

            if (SceneLoader.Instance != null) SceneLoader.Instance.Load(scene);
            else SceneManager.LoadScene(scene);
        }
    }
}

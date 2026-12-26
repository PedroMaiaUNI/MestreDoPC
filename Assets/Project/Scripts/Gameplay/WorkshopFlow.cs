using TMPro;
using UnityEngine;

namespace MestreDoPC
{
    // Etapas da montagem (GDD 3.1.2): encomenda > loja > bancada. Usado na Oficina e na arena contra a IA;
    // a Manutenção não tem este componente e segue livre.
    public class WorkshopFlow : Singleton<WorkshopFlow>
    {
        [SerializeField] private ShopPanel shop;
        [SerializeField] private TMP_Text shopButtonLabel;     // texto do botão Loja, que troca de etapa
        [SerializeField] private GameObject finishButton;      // Ligar PC: só na bancada
        [SerializeField] private GameObject videoText;

        [Header("Encomenda")]
        [SerializeField] private GameObject briefingPanel;
        [SerializeField] private TMP_Text briefingTitle;
        [SerializeField] private TMP_Text briefingText;

        [Header("Introdução das peças: só na Oficina, nível inicial")]
        [SerializeField] private SlidesPanel introPanel;
        [SerializeField] private GameObject introButton;       // rever as explicações

        public WorkshopPhase Phase { get; private set; } = WorkshopPhase.Briefing;

        // Sem o componente na cena (Manutenção), tudo é permitido.
        public static bool CanAssemble => Instance == null || Instance.Phase == WorkshopPhase.Assembly;
        public static bool InBriefing => Instance != null && Instance.Phase == WorkshopPhase.Briefing;
        public static bool InShop => Instance != null && Instance.Phase == WorkshopPhase.Shopping;

        private bool briefingFilled;

        private void Start()
        {
            briefingPanel.SetActive(true);
            finishButton.SetActive(false);
            videoText.SetActive(false);
        }

        // Espera a MissionSession sortear a missão.
        private void Update()
        {
            var session = MissionSession.Instance;
            if (briefingFilled || session == null || session.Mission == null) return;
            briefingFilled = true;

            var m = session.Mission;
            briefingTitle.text = m.title;
            string text = $"{m.clientBrief}\n\n{ClientWishes.Summary(m)}\n\nA missão só é cumprida se o PC atender a tudo o que foi pedido.";
            if (DifficultyRules.ShowLiveIssues)
                text += "\n\n<color=#8FB8E8>Como funciona: 1) compre as peças na loja. Se o processador tiver vídeo integrado, a placa de vídeo é opcional, e muitos já trazem o cooler; 2) vá para a bancada e arraste cada peça até o lugar dela, " +
                        "começando pelo gabinete e pela placa-mãe; 3) ligue o PC.</color>";
            briefingText.text = text;

            if (introPanel == null) return;
            bool beginner = m.mode == GameMode.Assembly && m.difficulty == Difficulty.Easy;
            introButton.SetActive(beginner);
            var save = SaveManager.Instance;
            if (!beginner || save == null || save.Data.partsIntroSeen) return;
            save.Data.partsIntroSeen = true;
            save.Save();
            OnShowIntro();
        }

        // Botão "Conhecer as peças".
        public void OnShowIntro() => introPanel.Show(CategoryInfo.IntroSlides(), "Ver encomenda");

        // Botão "Aceitar encomenda".
        public void OnAccept()
        {
            if (Phase != WorkshopPhase.Briefing) return;
            briefingPanel.SetActive(false);
            Enter(WorkshopPhase.Shopping);
        }

        // Botões Loja e X, e a tecla L.
        public void ToggleShop()
        {
            if (Phase == WorkshopPhase.Shopping) TryGoToBench();
            else if (Phase == WorkshopPhase.Assembly) Enter(WorkshopPhase.Shopping);
        }

        // Com peças incompatíveis não se passa para a montagem, e tentar custa pontos (GDD 2.1.2).
        private void TryGoToBench()
        {
            var conflicts = PartFitFilter.OwnedConflicts();
            if (conflicts.Count == 0)
            {
                Enter(WorkshopPhase.Assembly);
                return;
            }

            BuildManager.Instance.AddWrongAttempt();
            AudioManager.Play(Sfx.Error);
            string detail = DifficultyRules.ShowInstallFeedback
                ? conflicts[0] + (conflicts.Count > 1 ? $" (e mais {conflicts.Count - 1})" : "")
                : "Há peças que não funcionam juntas.";
            Say($"{detail} Devolva a peça errada antes de montar (-{ScoreCalculator.PenaltyPerWrongAttempt} pontos).");
        }

        private void Enter(WorkshopPhase phase)
        {
            Phase = phase;
            bool bench = phase == WorkshopPhase.Assembly;
            shop.SetOpen(!bench);
            shopButtonLabel.text = bench ? "Voltar à loja" : "Ir para a bancada";
            finishButton.SetActive(bench);
            videoText.SetActive(bench);
            if (WorkshopHUD.Instance != null) WorkshopHUD.Instance.RefreshIssues();
            Say(bench ? "Bancada: arraste as peças até os lugares delas." : "Loja: escolha as peças da encomenda.");
        }

        private static void Say(string message)
        {
            if (WorkshopHUD.Instance != null) WorkshopHUD.Instance.ShowMessage(message);
        }
    }
}

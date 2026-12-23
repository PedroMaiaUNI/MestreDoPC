using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MestreDoPC
{
    // Menu principal: Jogar > modo > dificuldade > cena do modo.
    // Os nomes dos métodos e dos campos serializados são os mesmos da versão anterior,
    // então os OnClick e as referências do Inspector continuam valendo.
    public class MainMenuController : MonoBehaviour
    {
        [Header("Painéis")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject modePanel;
        [SerializeField] private GameObject difficultyPanel;
        [SerializeField] private GameObject quitButton;

        [Header("Opcional: textos do painel de dificuldade que mudam conforme o modo")]
        [SerializeField] private TMP_Text difficultyTitle;                              // título do painel
        [SerializeField] private TMP_Text[] difficultyLabels = new TMP_Text[3];         // texto dos 3 botões, na ordem Fácil/Médio/Difícil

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

            ShowMain();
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
        }

        public void ShowMain() => Show(mainPanel);
        public void ShowModes() => Show(modePanel);

        private void ShowDifficultyFor(GameMode mode)
        {
            string title;
            string[] labels;

            switch (mode)
            {
                case GameMode.AIChallenge:
                    title = "Contra a IA: escolha o rival";
                    labels = new[] { "IA Amadora", "IA Técnica", "IA Mestre" };
                    break;
                case GameMode.Maintenance:
                    title = "Manutenção: escolha o nível";
                    labels = new[] { "Fácil", "Médio", "Difícil" };
                    break;
                default:
                    title = "Montagem: escolha a dificuldade";
                    labels = new[] { "Fácil", "Médio", "Difícil" };
                    break;
            }

            if (difficultyTitle != null) difficultyTitle.text = title;
            for (int i = 0; i < difficultyLabels.Length && i < labels.Length; i++)
                if (difficultyLabels[i] != null) difficultyLabels[i].text = labels[i];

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

            gm.CurrentDifficulty = (Difficulty)Mathf.Clamp(difficulty, 0, 2);
            gm.SetState(GameState.Playing);

            // Cada modo tem a sua cena: Montagem -> Workshop, Contra a IA -> arena da IA, Manutenção -> arena de manutenção.
            string scene = SceneNames.ForMode(gm.CurrentMode);
            Debug.Log($"[Menu] Modo {gm.CurrentMode}, dificuldade {gm.CurrentDifficulty} -> cena {scene}");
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

using UnityEngine;
using UnityEngine.SceneManagement;

namespace MestreDoPC
{
    public class PauseController : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private KeyCode key = KeyCode.P;

        public bool Paused { get; private set; }
        private static bool IsLoading => SceneLoader.Instance != null && SceneLoader.Instance.IsLoading;

        private void Update()
        {
            if (IsLoading) return;   // pausar no meio da troca de cena congelaria a próxima
            if (Input.GetKeyDown(key) || Input.GetKeyDown(KeyCode.Escape)) SetPaused(!Paused);
        }

        // Aba do navegador em segundo plano: pausa sozinho (no WebGL costuma funcionar).
        private void OnApplicationFocus(bool focus)
        {
            if (!focus && !Paused && !IsLoading) SetPaused(true);
        }

        private void OnDestroy() => Time.timeScale = 1f;   // nunca sai de uma cena com o jogo congelado

        public void SetPaused(bool paused)
        {
            Paused = paused;
            Time.timeScale = paused ? 0f : 1f;
            pausePanel.SetActive(paused);
        }

        // Ligar nos botões (OnClick, sem parâmetro).
        public void OnResume() => SetPaused(false);


        // Recomeça a mesma missão do zero (orçamento, tempo e peças).
        public void OnRestart()
        {
            if (IsLoading) return;
            MissionPicker.RepeatNext();
            Go(SceneManager.GetActiveScene().name);
        }

        public void OnMainMenu() => Go(SceneNames.MainMenu);

        private static void Go(string scene)
        {
            Time.timeScale = 1f;
            if (SceneLoader.Instance != null) SceneLoader.Instance.Load(scene);
            else SceneManager.LoadScene(scene);
        }
    }
}

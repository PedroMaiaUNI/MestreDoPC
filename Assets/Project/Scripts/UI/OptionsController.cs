using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MestreDoPC
{
    // Volumes e mudo ficam no AudioSettingsPanel; tela cheia, no FullscreenButton.
    public class OptionsController : MonoBehaviour
    {
        [SerializeField] private TMP_Text messagesLabel;

        private void Start() => RefreshMessagesLabel();

        // Ligar nos botões (OnClick, sem parâmetro).
        public void OnToggleMessages()
        {
            if (SaveManager.Instance == null) return;
            var settings = SaveManager.Instance.Data;
            settings.longMessages = !settings.longMessages;
            SaveManager.Instance.Save();
            RefreshMessagesLabel();
        }

        public void OnReplayStory()
        {
            MainMenuController.ReplayStory = true;
            OnMainMenu();
        }

        public void OnMainMenu()
        {
            if (SceneLoader.Instance != null) SceneLoader.Instance.Load(SceneNames.MainMenu);
            else SceneManager.LoadScene(SceneNames.MainMenu);
        }

        private void RefreshMessagesLabel()
        {
            bool isLong = SaveManager.Instance != null && SaveManager.Instance.Data.longMessages;
            if (messagesLabel != null) messagesLabel.text = isLong ? "Avisos: longos" : "Avisos: normais";
        }
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Volumes e mudo. O mesmo componente serve à tela de Opções e ao menu de pausa.
    public class AudioSettingsPanel : MonoBehaviour
    {
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Button muteButton;
        [SerializeField] private TMP_Text muteLabel;

        private const float SaveDelay = 0.4f;   // grava depois que o jogador para de arrastar
        private float saveTimer = -1f;
        private bool previewSfx;

        private static SaveData Settings => SaveManager.Instance != null ? SaveManager.Instance.Data : null;

        private void Awake()
        {
            masterSlider.onValueChanged.AddListener(v => Change(s => s.masterVolume = v, true));
            musicSlider.onValueChanged.AddListener(v => Change(s => s.musicVolume = v, false));
            sfxSlider.onValueChanged.AddListener(v => Change(s => s.sfxVolume = v, true));
            muteButton.onClick.AddListener(ToggleMute);
        }

        private void OnEnable()
        {
            var s = Settings;
            if (s == null) return;   // cena aberta fora da Boot
            masterSlider.SetValueWithoutNotify(s.masterVolume);
            musicSlider.SetValueWithoutNotify(s.musicVolume);
            sfxSlider.SetValueWithoutNotify(s.sfxVolume);
            RefreshMuteLabel();
        }

        private void OnDisable()
        {
            if (saveTimer >= 0f) Save();
        }

        private void Update()
        {
            if (saveTimer < 0f) return;
            saveTimer -= Time.unscaledDeltaTime;
            if (saveTimer >= 0f) return;
            Save();
            if (previewSfx) AudioManager.Play(Sfx.Snap);   // amostra do novo volume
            previewSfx = false;
        }

        private void ToggleMute()
        {
            Change(s => s.muted = !s.muted, false);
            RefreshMuteLabel();
        }

        private void Change(System.Action<SaveData> apply, bool preview)
        {
            var s = Settings;
            if (s == null) return;
            apply(s);
            AudioManager.RefreshVolumes();
            previewSfx |= preview;
            saveTimer = SaveDelay;
        }

        private void Save()
        {
            saveTimer = -1f;
            if (SaveManager.Instance != null) SaveManager.Instance.Save();
        }

        private void RefreshMuteLabel()
        {
            if (muteLabel != null) muteLabel.text = Settings != null && Settings.muted ? "Som: mudo" : "Som: ligado";
        }
    }
}

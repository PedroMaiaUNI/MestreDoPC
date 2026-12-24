using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Fica no objeto Managers da 00_Boot e vive o jogo todo.
    // Escolhe a música pela cena; os efeitos são pedidos com AudioManager.Play(Sfx.X).
    // Os áudios ficam no AudioLibrarySO: para trocar um som não é preciso mexer no código.
    public class AudioManager : Singleton<AudioManager>
    {
        [SerializeField] private AudioLibrarySO library;
        [SerializeField] private float musicFadeSeconds = 0.6f;

        private AudioSource sfxSource;
        private AudioSource jingleSource;
        private AudioSource musicSource;
        private AudioSource ambientSource;
        private AudioListener ownListener;

        private MusicTrack currentTrack = MusicTrack.None;
        private Sound musicSound;    // o que está em musicSource (durante a troca, ainda é a faixa anterior)
        private Sound jingleSound;
        private float musicFade = 1f;
        private Coroutine musicRoutine;
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this) return;

            sfxSource = NewSource(false);
            jingleSource = NewSource(false);
            musicSource = NewSource(true);
            ambientSource = NewSource(true);

            ownListener = gameObject.AddComponent<AudioListener>();
            ownListener.enabled = false;

            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void Start()
        {
            if (Instance == this) EnsureListener();
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= HandleSceneLoaded;

        private AudioSource NewSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        // ---------------------------------------------------------------- uso pelo jogo

        // Seguro de chamar de qualquer lugar: sem AudioManager (cena aberta fora da Boot) não faz nada.
        public static void Play(Sfx sfx)
        {
            if (Instance == null || Instance.library == null) return;
            var sound = Instance.library.Get(sfx);
            if (sound == null || sound.clip == null) return;
            Instance.sfxSource.PlayOneShot(sound.clip, sound.volume * SfxVolume);
        }

        // Tela de avaliação: > 0 vitória, < 0 derrota, 0 empate (sem música curta).
        public static void PlayOutcome(int outcome)
        {
            if (Instance == null || Instance.library == null) return;
            if (outcome != 0) Instance.StartMusic(MusicTrack.Menu, outcome > 0 ? Instance.library.victory : Instance.library.defeat);
            else Instance.StartMusic(MusicTrack.Menu, null);
        }

        // Chamar depois de mudar volume ou mudo no SaveData.
        public static void RefreshVolumes()
        {
            if (Instance != null) Instance.ApplyVolumes();
        }

        // ---------------------------------------------------------------- música e ambiente por cena

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureListener();
            if (library == null) return;

            // Na avaliação quem decide é o EvaluationController, que chama PlayOutcome.
            if (scene.name != SceneNames.Evaluation) StartMusic(TrackFor(scene.name), null);

            bool inGame = scene.name == SceneNames.Workshop || scene.name == SceneNames.MaintenanceArena ||
                          scene.name == SceneNames.AIArena;
            var ambient = library.ambientWorkshop;
            if (inGame && ambient != null && ambient.clip != null)
            {
                if (ambientSource.isPlaying && ambientSource.clip == ambient.clip) return;
                ambientSource.clip = ambient.clip;
                ApplyVolumes();
                ambientSource.Play();
            }
            else ambientSource.Stop();
        }

        private static MusicTrack TrackFor(string scene)
        {
            switch (scene)
            {
                case SceneNames.Boot:             return MusicTrack.None;
                case SceneNames.Workshop:         return MusicTrack.Assembly;
                case SceneNames.MaintenanceArena: return MusicTrack.Maintenance;
                case SceneNames.AIArena:          return MusicTrack.AIChallenge;
                default:                          return MusicTrack.Menu;
            }
        }

        private void StartMusic(MusicTrack track, Sound jingle)
        {
            // Mesma música já em andamento (ex.: menu > opções > menu): não recomeça.
            if (jingle == null && track == currentTrack) return;

            currentTrack = track;
            if (musicRoutine != null) StopCoroutine(musicRoutine);
            musicRoutine = StartCoroutine(MusicRoutine(track, jingle));
        }

        // Baixa a música atual, toca a música curta (se houver) e sobe a próxima.
        // Tempo não escalado: funciona com o jogo pausado.
        private IEnumerator MusicRoutine(MusicTrack track, Sound jingle)
        {
            jingleSource.Stop();
            if (musicSource.isPlaying) yield return FadeMusic(0f);
            musicSource.Stop();

            if (jingle != null && jingle.clip != null)
            {
                jingleSound = jingle;
                jingleSource.clip = jingle.clip;
                ApplyVolumes();
                jingleSource.Play();
                yield return new WaitForSecondsRealtime(jingle.clip.length);
            }

            var next = library.Get(track);
            if (next != null && next.clip != null)
            {
                musicSound = next;
                musicSource.clip = next.clip;
                musicFade = 0f;
                ApplyVolumes();
                musicSource.Play();
                yield return FadeMusic(1f);
            }
            musicRoutine = null;
        }

        private IEnumerator FadeMusic(float target)
        {
            float speed = 1f / Mathf.Max(0.01f, musicFadeSeconds);
            while (!Mathf.Approximately(musicFade, target))
            {
                musicFade = Mathf.MoveTowards(musicFade, target, speed * Time.unscaledDeltaTime);
                ApplyVolumes();
                yield return null;
            }
        }

        // ---------------------------------------------------------------- volumes

        private static SaveData Settings => SaveManager.Instance != null ? SaveManager.Instance.Data : null;

        private static float MasterVolume
        {
            get
            {
                var s = Settings;
                if (s == null) return 1f;
                return s.muted ? 0f : s.masterVolume;
            }
        }

        private static float SfxVolume => MasterVolume * (Settings != null ? Settings.sfxVolume : 1f);
        private static float MusicVolume => MasterVolume * (Settings != null ? Settings.musicVolume : 1f);

        private void ApplyVolumes()
        {
            musicSource.volume = VolumeOf(musicSound) * MusicVolume * musicFade;
            jingleSource.volume = VolumeOf(jingleSound) * MusicVolume;
            ambientSource.volume = VolumeOf(library != null ? library.ambientWorkshop : null) * SfxVolume;
        }

        private static float VolumeOf(Sound sound) => sound != null ? sound.volume : 1f;

        // ---------------------------------------------------------------- apoio

        // A cena de avaliação não tem câmera, logo não tem AudioListener: sem isto ela ficaria muda.
        private void EnsureListener()
        {
            ownListener.enabled = false;
            foreach (var listener in FindObjectsOfType<AudioListener>())
                if (listener != ownListener && listener.isActiveAndEnabled) return;
            ownListener.enabled = true;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0) && PointerOverControl()) Play(Sfx.Click);
        }

        // Só botões, sliders etc. fazem som de clique (fundo de painel não).
        private bool PointerOverControl()
        {
            var system = EventSystem.current;
            if (system == null) return false;
            uiHits.Clear();
            system.RaycastAll(new PointerEventData(system) { position = Input.mousePosition }, uiHits);
            if (uiHits.Count == 0) return false;
            var control = uiHits[0].gameObject.GetComponentInParent<Selectable>();
            return control != null && control.IsInteractable();
        }
    }
}

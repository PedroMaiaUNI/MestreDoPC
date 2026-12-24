using System;
using UnityEngine;

namespace MestreDoPC
{
    // Efeitos do jogo. Para criar um novo: acrescente aqui, no AudioLibrarySO e no Get(Sfx).
    public enum Sfx
    {
        Click, Pick, Snap, Remove, Purchase, Refund, Error, Warning, Clean, PowerOn, PowerFail, ServiceDone
    }

    public enum MusicTrack { None, Menu, Assembly, Maintenance, AIChallenge }

    // Um áudio e o volume dele. Trocar o som definitivo = arrastar outro clipe para "clip" no Inspector.
    [Serializable]
    public class Sound
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    // Todos os áudios do jogo em um lugar só: Assets/Project/Audio/AUDIO_LIBRARY.asset.
    // Campo vazio = sem som (nada quebra).
    [CreateAssetMenu(menuName = "MestreDoPC/Audio Library")]
    public class AudioLibrarySO : ScriptableObject
    {
        [Header("Efeitos: interface")]
        public Sound click;
        public Sound error;
        public Sound warning;

        [Header("Efeitos: peças e loja")]
        public Sound pick;
        public Sound snap;
        public Sound remove;
        public Sound purchase;
        public Sound refund;

        [Header("Efeitos: serviço")]
        public Sound clean;
        public Sound powerOn;
        public Sound powerFail;
        public Sound serviceDone;

        [Header("Músicas (em repetição)")]
        public Sound musicMenu;
        public Sound musicAssembly;
        public Sound musicMaintenance;
        public Sound musicAIChallenge;

        [Header("Músicas curtas do resultado (tocam uma vez)")]
        public Sound victory;
        public Sound defeat;

        [Header("Som ambiente da oficina e das arenas (em repetição)")]
        public Sound ambientWorkshop;

        public Sound Get(Sfx sfx) => sfx switch
        {
            Sfx.Click       => click,
            Sfx.Pick        => pick,
            Sfx.Snap        => snap,
            Sfx.Remove      => remove,
            Sfx.Purchase    => purchase,
            Sfx.Refund      => refund,
            Sfx.Error       => error,
            Sfx.Warning     => warning,
            Sfx.Clean       => clean,
            Sfx.PowerOn     => powerOn,
            Sfx.PowerFail   => powerFail,
            Sfx.ServiceDone => serviceDone,
            _               => null
        };

        public Sound Get(MusicTrack track) => track switch
        {
            MusicTrack.Menu        => musicMenu,
            MusicTrack.Assembly    => musicAssembly,
            MusicTrack.Maintenance => musicMaintenance,
            MusicTrack.AIChallenge => musicAIChallenge,
            _                      => null
        };
    }
}

using System;
using UnityEngine;

namespace MestreDoPC
{
    // Formatos de peça que têm modelo próprio (armazenamento e gabinete têm mais de um).
    public enum PartShape { Motherboard, Cpu, Ram, SsdSata, Hdd, SsdNvme, Gpu, Psu, Cooler, CaseClosed, CaseOpen }

    // Modelos 3D e ícones das peças. Fica em Resources para funcionar em qualquer cena.
    // Trocar um modelo provisório pelo definitivo = arrastar o novo no campo "model": o tamanho é ajustado sozinho.
    // Para um modelo só de uma peça específica, use o campo "prefab" da própria peça.
    [CreateAssetMenu(menuName = "MestreDoPC/Part Model Library")]
    public class PartModelLibrarySO : ScriptableObject
    {
        public const string ResourceName = "PART_MODEL_LIBRARY";

        [Serializable]
        public class Entry
        {
            public PartShape shape;
            [Tooltip("Com o eixo Y para cima. Filhos com nome começando em \"Fan\" giram quando o PC liga.")]
            public GameObject model;
            [Tooltip("Ícone da loja e do Manual.")]
            public Sprite icon;
        }

        [SerializeField] private Entry[] entries = Array.Empty<Entry>();
        [Tooltip("Material das faíscas quando o PC não liga.")]
        public Material sparkMaterial;

        private static PartModelLibrarySO instance;

        public static PartModelLibrarySO Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<PartModelLibrarySO>(ResourceName);
                    if (instance == null) Debug.LogWarning($"{ResourceName} não encontrado em Resources: usando blocos simples.");
                }
                return instance;
            }
        }

        public Entry Get(PartShape shape)
        {
            foreach (var e in entries) if (e.shape == shape) return e;
            return null;
        }

        public static GameObject ModelOf(PartShape shape) => Instance != null ? Instance.Get(shape)?.model : null;

        // Ícone próprio da peça, se houver; senão, o ícone do formato dela.
        public static Sprite IconOf(ComponentDataSO data)
            => data.icon != null ? data.icon : IconOf(ShapeOf(data));

        public static Sprite IconOf(ComponentCategory category) => IconOf(ShapeOf(category));

        private static Sprite IconOf(PartShape shape) => Instance != null ? Instance.Get(shape)?.icon : null;

        public static PartShape ShapeOf(ComponentDataSO data)
        {
            if (data is StorageDataSO s)
                return s.type == StorageType.NVMe ? PartShape.SsdNvme
                     : s.type == StorageType.HDD ? PartShape.Hdd : PartShape.SsdSata;
            return ShapeOf(data.Category);
        }

        public static PartShape ShapeOf(ComponentCategory category) => category switch
        {
            ComponentCategory.Motherboard => PartShape.Motherboard,
            ComponentCategory.Cpu         => PartShape.Cpu,
            ComponentCategory.Ram         => PartShape.Ram,
            ComponentCategory.Storage     => PartShape.SsdSata,
            ComponentCategory.Gpu         => PartShape.Gpu,
            ComponentCategory.Psu         => PartShape.Psu,
            ComponentCategory.Cooler      => PartShape.Cooler,
            _                             => PartShape.CaseClosed
        };
    }
}

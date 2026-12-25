using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MestreDoPC
{
    // Bandeja: guarda as peças compradas que não estão no PC. Cada peça ocupa o primeiro espaço livre que a comporta.
    // Vender ou instalar uma peça libera o espaço dela, e as outras não saem do lugar.
    public class TrayManager : Singleton<TrayManager>
    {
        private const float LayerHeight = 0.42f;   // bandeja cheia: a peça fica por cima das outras

        [SerializeField] private Transform origin;       // centro da primeira fileira
        [SerializeField] private float rowWidth = 3f;
        [SerializeField] private float rowSpacing = 0.9f;
        [SerializeField] private int rows = 2;           // uma terceira fileira já ficaria fora da câmera
        [SerializeField] private float gap = 0.1f;

        private readonly List<PartView> parts = new List<PartView>();
        public IReadOnlyList<PartView> Parts => parts;   // tudo o que foi comprado e não devolvido
        public event Action OnChanged;

        public PartView Spawn(ComponentDataSO data)
        {
            var view = PartFactory.Create(data, origin.position, origin.rotation);
            view.TrayWidth = WidthOf(view.gameObject);   // medida aqui: na bancada o gabinete abre e fica bem maior

            var pos = FreeSpot(view);
            view.SetHome(pos);
            view.Motion.GlideFrom(pos + Vector3.up * 0.5f, 0.3f, true);   // cai na bandeja

            parts.Add(view);
            OnChanged?.Invoke();
            return view;
        }

        public void Forget(PartView view)
        {
            if (parts.Remove(view)) OnChanged?.Invoke();
        }

        // Para onde a peça volta: o lugar de antes, se ninguém o ocupou enquanto ela estava no PC.
        // As peças originais da Manutenção não são da bandeja e têm lugar próprio.
        public Vector3 HomeFor(PartView view)
        {
            if (!parts.Contains(view)) return view.HomePosition;

            Vector3 home = view.HomePosition;
            float left = home.x - view.TrayWidth * 0.5f;
            bool free = !Neighbors(view, home.z, LayerOf(view))
                .Any(p => Left(p) < left + view.TrayWidth && Left(p) + p.TrayWidth > left);
            return free ? home : FreeSpot(view);
        }

        // ---------------------------------------------------------------- espaço

        private Vector3 FreeSpot(PartView view)
        {
            float start = origin.position.x - rowWidth * 0.5f;
            for (int layer = 0; ; layer++)
                for (int row = 0; row < rows; row++)
                {
                    float z = origin.position.z - row * rowSpacing;
                    float x = start;
                    foreach (var p in Neighbors(view, z, layer).OrderBy(Left))
                    {
                        if (x + view.TrayWidth <= Left(p) - gap) break;   // cabe antes desta peça
                        x = Mathf.Max(x, Left(p) + p.TrayWidth + gap);
                    }
                    if (x > start && x + view.TrayWidth > start + rowWidth) continue;

                    // A peça fica apoiada na bancada, seja qual for a altura dela.
                    return new Vector3(x + view.TrayWidth * 0.5f, PartFactory.TrayHeight(view.Data) + layer * LayerHeight, z);
                }
        }

        // Peças soltas na mesma fileira e camada. As instaladas não ocupam a bandeja.
        private IEnumerable<PartView> Neighbors(PartView view, float z, int layer)
            => parts.Where(p => p != null && p != view && p.CurrentSlot == null &&
                                Mathf.Abs(p.HomePosition.z - z) < 0.01f && LayerOf(p) == layer);

        private static float Left(PartView p) => p.HomePosition.x - p.TrayWidth * 0.5f;

        private static int LayerOf(PartView p)
            => Mathf.RoundToInt((p.HomePosition.y - PartFactory.TrayHeight(p.Data)) / LayerHeight);

        private static float WidthOf(GameObject go) => PartFactory.BoundsOf(go).size.x;
    }
}

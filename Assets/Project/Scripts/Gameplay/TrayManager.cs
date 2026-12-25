using System;
using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    public class TrayManager : Singleton<TrayManager>
    {
        [SerializeField] private Transform origin;
        [SerializeField] private float rowWidth = 3f;
        [SerializeField] private float rowSpacing = 0.9f;
        [SerializeField] private float gap = 0.1f;

        private readonly List<PartView> parts = new List<PartView>();
        public IReadOnlyList<PartView> Parts => parts;   // tudo o que foi comprado e não devolvido
        public event Action OnChanged;
        private float cursorX;
        private int rowIndex;

        public PartView Spawn(ComponentDataSO data)
        {
            var view = PartFactory.Create(data, origin.position, origin.rotation);
            float w = WidthOf(view.gameObject);

            if (cursorX > 0f && cursorX + w > rowWidth)
            {
                cursorX = 0f;
                rowIndex++;
            }

            var pos = NextPosition(data, w);
            view.SetHome(pos);
            view.Motion.GlideFrom(pos + Vector3.up * 0.5f, 0.3f, true);   // cai na bandeja

            cursorX += w + gap;
            parts.Add(view);
            OnChanged?.Invoke();
            return view;
        }

        // A peça fica apoiada na bancada, seja qual for a altura dela.
        private Vector3 NextPosition(ComponentDataSO data, float width)
        {
            var p = origin.position + new Vector3(-rowWidth * 0.5f + cursorX + width * 0.5f, 0f, -rowIndex * rowSpacing);
            p.y = PartFactory.TrayHeight(data);
            return p;
        }

        private static float WidthOf(GameObject go)
        {
            var rends = go.GetComponentsInChildren<Renderer>();
            if (rends.Length == 0) return 0.3f;
            var b = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
            return b.size.x;
        }

        public void Forget(PartView view)
        {
            if (!parts.Remove(view)) return;

            cursorX = 0f;
            rowIndex = 0;
            foreach (var p in parts)
            {
                if (p == null) continue;

                float w = WidthOf(p.gameObject);
                if (cursorX > 0f && cursorX + w > rowWidth)
                {
                    cursorX = 0f;
                    rowIndex++;
                }

                var pos = NextPosition(p.Data, w);
                p.SetHomeKeepPosition(pos);
                if (p.CurrentSlot == null) p.SendHome();

                cursorX += w + gap;
            }
            OnChanged?.Invoke();
        }
    }
}

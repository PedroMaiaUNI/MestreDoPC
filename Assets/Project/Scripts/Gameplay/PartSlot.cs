using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    public class PartSlot : MonoBehaviour
    {
        private static readonly List<PartSlot> all = new List<PartSlot>();
        public static IReadOnlyList<PartSlot> All => all;

        public ComponentCategory category;
        public bool requiresMotherboard;          // CPU, cooler, RAM, GPU e M.2 só encaixam com a placa-mãe instalada
        public Transform snapPoint;               // vazio = usa o próprio transform
        public Material hologramMaterial;

        [Tooltip("Só para armazenamento. Marcado: baia de HD e SSD SATA. Desmarcado: slot M.2 (NVMe), na placa-mãe.")]
        public bool sataBay;

        public PartView Installed { get; private set; }

        private GameObject hologram;

        private void OnEnable() => all.Add(this);
        private void OnDisable() => all.Remove(this);

        private void Awake()
        {
            if (snapPoint == null) snapPoint = transform;

            hologram = MakeHologram(snapPoint, HologramShape());
        }

        private PartShape HologramShape() => category switch
        {
            ComponentCategory.Case => PartShape.CaseOpen,
            ComponentCategory.Storage => sataBay ? PartShape.SsdSata : PartShape.SsdNvme,
            _ => PartModelLibrarySO.ShapeOf(category)
        };

        private GameObject MakeHologram(Transform parent, PartShape shape)
        {
            var h = PartFactory.CreateVisual(shape);
            h.name = "Hologram";
            foreach (var c in h.GetComponents<Collider>()) Destroy(c);
            if (hologramMaterial != null)
                foreach (var r in h.GetComponentsInChildren<Renderer>())
                {
                    var all = new Material[r.sharedMaterials.Length];
                    for (int i = 0; i < all.Length; i++) all[i] = hologramMaterial;
                    r.sharedMaterials = all;
                }

            h.transform.SetParent(parent, false);
            h.transform.localPosition = Vector3.zero;
            h.transform.localRotation = Quaternion.identity;
            h.SetActive(false);
            return h;
        }

        // Categoria certa e, no armazenamento, o encaixe certo: NVMe no M.2, HD e SSD SATA na baia.
        public bool Accepts(ComponentDataSO data)
            => data.Category == category && (!(data is StorageDataSO s) || (s.type != StorageType.NVMe) == sataBay);

        public void SetHighlight(bool on)
            => hologram.SetActive(on && Installed == null && DifficultyRules.ShowHolograms);

        public void Place(PartView part, bool animate = true)
        {
            Installed = part;
            part.CurrentSlot = this;
            part.InstallCount++;

            part.SetOpen(true);
            Vector3 from = part.Motion.VisiblePosition;

            part.transform.SetPositionAndRotation(snapPoint.position, snapPoint.rotation);
            if (animate) part.Motion.GlideFrom(from, 0.16f, true);

            hologram.SetActive(false);
        }

        public void Clear()
        {
            if (Installed == null) return;
            Installed.SetOpen(false);
            Installed.CurrentSlot = null;
            Installed = null;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    public enum PartFeedback { None, Warning, Error }

    public class PartView : MonoBehaviour
    {
        private const float FeedbackStrength = 0.7f;   // quanto da cor de alerta cobre a cor da peça

        public ComponentDataSO Data { get; private set; }
        public PartSlot CurrentSlot { get; set; }
        public Vector3 HomePosition { get; private set; }
        public Quaternion HomeRotation { get; private set; }
        public int PurchasePrice { get; set; } = -1;     //(-1 = peça que não foi comprada)
        public bool IsBundled { get; set; }
        public PartView BundledChild { get; set; }
        public bool Sellable => PurchasePrice >= 0 && !IsBundled;
        public PartMotion Motion { get; private set; }
        public float TrayWidth { get; set; }   // largura que ocupa na bandeja

        private readonly List<Material> materials = new List<Material>();
        private readonly List<Color> baseColors = new List<Color>();
        private GameObject closedVisual, openVisual;   // openVisual: só o gabinete tem

        public void Init(ComponentDataSO data, Vector3 homePosition, Quaternion homeRotation,
                         Transform body, GameObject visual, GameObject open)
        {
            Data = data;
            HomePosition = homePosition;
            HomeRotation = homeRotation;
            closedVisual = visual;
            openVisual = open;

            Motion = gameObject.AddComponent<PartMotion>();
            Motion.Init(body);

            foreach (var r in GetComponentsInChildren<Renderer>(true))
                foreach (var m in r.materials)
                {
                    if (!m.HasProperty("_BaseColor") && !m.HasProperty("_Color")) continue;
                    materials.Add(m);
                    baseColors.Add(m.color);
                }
        }

        // Usado pela bandeja ao posicionar a peça definitivamente.
        public void SetHome(Vector3 position)
        {
            HomePosition = position;
            transform.position = position;
        }

        public void SendHome()
        {
            if (TrayManager.Instance != null) HomePosition = TrayManager.Instance.HomeFor(this);
            Vector3 from = Motion.VisiblePosition;
            transform.SetPositionAndRotation(HomePosition, HomeRotation);
            Motion.GlideFrom(from, 0.25f);
        }

        // Gabinete: fechado na bandeja, aberto na bancada.
        public void SetOpen(bool open)
        {
            if (openVisual == null) return;
            closedVisual.SetActive(!open);
            openVisual.SetActive(open);
        }

        public void SetFeedback(PartFeedback feedback)
        {
            for (int i = 0; i < materials.Count; i++)
            {
                materials[i].color = feedback switch
                {
                    PartFeedback.Error   => Color.Lerp(baseColors[i], Color.red, FeedbackStrength),
                    PartFeedback.Warning => Color.Lerp(baseColors[i], Color.yellow, FeedbackStrength),
                    _                    => baseColors[i]
                };
            }
            if (feedback == PartFeedback.Error) Motion.Shake();
        }

        public int InstallCount { get; set; }
    }
}

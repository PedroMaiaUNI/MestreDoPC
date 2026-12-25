using UnityEngine;

namespace MestreDoPC
{
    // Só na tela do Manual: mostra o modelo 3D da categoria ou da peça escolhida, no lugar do ícone do ManualPanel.
    // Os modelos são os mesmos da bancada (PART_MODEL_LIBRARY): trocar lá troca aqui também.
    public class ManualModelViewer : MonoBehaviour
    {
        [SerializeField] private Transform stage;            // onde o modelo aparece, no centro da câmera
        [SerializeField] private float modelRadius = 70f;    // tamanho do modelo na imagem
        [SerializeField] private ModelRotation rotation;

        private ManualPanel panel;
        private GameObject current;

        private void Awake()
        {
            panel = FindObjectOfType<ManualPanel>(true);
            if (panel == null) return;
            panel.Uses3DPreview = true;
            panel.OnPartShown += Show;
        }

        private void OnDestroy()
        {
            if (panel != null) panel.OnPartShown -= Show;
        }

        // data nulo = só a categoria foi escolhida.
        private void Show(ComponentCategory category, ComponentDataSO data)
        {
            if (current != null) Destroy(current);

            current = PartFactory.CreatePreview(category, data);
            Bounds b = PartFactory.BoundsOf(current);
            float scale = modelRadius / Mathf.Max(0.0001f, b.extents.magnitude);

            // Peças finas aparecem mais de cima; as que são compridas para o fundo, mais de lado.
            float tilt = b.size.y < 0.25f * Mathf.Max(b.size.x, b.size.z) ? -52f : -28f;
            float turn = b.size.z > b.size.x * 1.2f ? 62f : 30f;
            stage.rotation = Quaternion.Euler(tilt, 0f, 0f) * Quaternion.Euler(0f, turn, 0f);

            var t = current.transform;
            t.SetParent(stage, false);
            t.localScale = Vector3.one * scale;
            t.localPosition = -b.center * scale;
            rotation.SetModel(stage);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Só na tela do Manual: mostra o modelo 3D da categoria aberta, por cima do quadrado do ManualPanel.
    public class ManualModelViewer : MonoBehaviour
    {
        [Header("Modelos, na ordem do enum ComponentCategory")]
        [SerializeField] private GameObject[] models = new GameObject[8];
        [SerializeField] private ModelRotation rotation;

        private ManualPanel panel;
        private RawImage view;

        private void Awake()
        {
            view = GetComponent<RawImage>();
            foreach (var m in models) if (m != null) m.SetActive(false);
            panel = FindObjectOfType<ManualPanel>(true);
            if (panel != null) panel.OnCategoryChanged += Show;
        }

        private void OnDestroy()
        {
            if (panel != null) panel.OnCategoryChanged -= Show;
        }

        private void Show(ComponentCategory category)
        {
            for (int i = 0; i < models.Length; i++)
                if (models[i] != null) models[i].SetActive(i == (int)category);
            int index = (int)category;
            var current = index < models.Length ? models[index] : null;
            // Categoria sem modelo 3D: esconde a imagem e deixa aparecer o quadrado do ManualPanel.
            if (view != null) view.enabled = current != null;
            rotation.SetModel(current != null ? current.transform : null);
        }
    }
}

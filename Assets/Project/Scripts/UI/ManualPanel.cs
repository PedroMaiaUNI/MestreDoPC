using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Manual de Peças: categorias > lista de modelos > ficha técnica, tudo lido do banco de peças.
    // O mesmo prefab serve à tela do Manual (abre sozinho; Voltar leva ao menu) e às partidas
    // (abre pelo botão Manual ou pela tecla M; o relógio continua correndo).
    public class ManualPanel : MonoBehaviour
    {
        [SerializeField] private ComponentDatabaseSO database;
        [SerializeField] private GameObject window;
        [SerializeField] private Button openButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text closeLabel;

        [Header("Categorias, na ordem do enum ComponentCategory")]
        [SerializeField] private Button[] categoryButtons = new Button[8];

        [Header("Lista de modelos")]
        [SerializeField] private Transform listContainer;
        [SerializeField] private ScrollRect listScroll;
        [SerializeField] private Button entryPrefab;

        [Header("Ficha")]
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text sheetText;
        [SerializeField] private Image previewImage;
        [SerializeField] private TMP_Text previewLabel;

        private static readonly Color Normal = new Color(0.25f, 0.27f, 0.33f);
        private static readonly Color Selected = new Color(0.20f, 0.55f, 0.95f);

        private readonly List<Button> entries = new List<Button>();
        private bool standalone;

        public ComponentCategory Category { get; private set; }
        public bool Uses3DPreview { get; set; }   // a tela do Manual mostra o modelo 3D no lugar do ícone
        public bool IsOpen => window.activeSelf;

        // Usado pelo ManualModelViewer para trocar o modelo 3D. Peça nula = só a categoria foi escolhida.
        public event Action<ComponentCategory, ComponentDataSO> OnPartShown;

        private void Start()
        {
            standalone = SceneManager.GetActiveScene().name == SceneNames.PartsManual;

            for (int i = 0; i < categoryButtons.Length; i++)
            {
                var category = (ComponentCategory)i;
                categoryButtons[i].onClick.AddListener(() => ShowCategory(category));
            }
            openButton.onClick.AddListener(Open);
            closeButton.onClick.AddListener(Close);
            closeLabel.text = standalone ? "Voltar" : "Fechar";

            // No nível difícil não há ajuda durante a partida (GDD 2.1.1).
            openButton.gameObject.SetActive(!standalone && DifficultyRules.ShowPartExplanations);
            window.SetActive(standalone);
            if (standalone) ShowCategory(ComponentCategory.Motherboard);
        }

        private void Update()
        {
            if (standalone || Time.timeScale == 0f || !DifficultyRules.ShowPartExplanations) return;
            if (!Input.GetKeyDown(KeyCode.M)) return;
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            window.SetActive(true);
            ShowCategory(Category);
        }

        public void Close()
        {
            if (!standalone)
            {
                window.SetActive(false);
                return;
            }
            if (SceneLoader.Instance != null) SceneLoader.Instance.Load(SceneNames.MainMenu);
            else SceneManager.LoadScene(SceneNames.MainMenu);
        }

        // ---------------------------------------------------------------- categoria

        public void ShowCategory(ComponentCategory category)
        {
            Category = category;
            for (int i = 0; i < categoryButtons.Length; i++)
                categoryButtons[i].image.color = i == (int)category ? Selected : Normal;

            foreach (var e in entries) if (e != null) Destroy(e.gameObject);
            entries.Clear();

            var parts = database.GetByCategory(category).OrderBy(p => p.price).ToList();
            foreach (var part in parts)
            {
                var data = part;
                var entry = Instantiate(entryPrefab, listContainer);
                entry.name = "Entry_" + data.id;
                entry.image.color = Normal;
                entry.GetComponentInChildren<TMP_Text>().text = data.DisplayName;
                entry.onClick.AddListener(() => ShowPart(data, entry));
                entries.Add(entry);
            }
            listScroll.verticalNormalizedPosition = 1f;

            nameText.text = CategoryLabels.Of(category);
            descriptionText.text = CategoryInfo.Role(category);
            sheetText.text = CategoryInfo.Tip(category) + "\n\n" + PriceRange(parts) + "\n\n<color=#AAAAAA>Escolha um modelo na lista para ver a ficha técnica.</color>";
            ShowPreview(category, PartModelLibrarySO.IconOf(category));
            OnPartShown?.Invoke(category, null);
        }

        private static string PriceRange(List<ComponentDataSO> parts)
        {
            var sold = parts.Where(p => p.soldSeparately).ToList();
            if (sold.Count == 0) return "";
            return $"Faixa de preço: R$ {sold.Min(p => p.price):N0} a R$ {sold.Max(p => p.price):N0}   ({parts.Count} modelos)";
        }

        // ---------------------------------------------------------------- ficha

        private void ShowPart(ComponentDataSO data, Button entry)
        {
            foreach (var e in entries) e.image.color = e == entry ? Selected : Normal;

            nameText.text = data.DisplayName;
            descriptionText.text = data.description;

            var sb = new StringBuilder();
            Row(sb, "Marca", data.brand);
            Row(sb, "Modelo", data.model);
            Row(sb, "Preço", data.soldSeparately ? $"R$ {data.price:N0}" : "Não é vendido separado");
            foreach (var (label, value) in data.SpecSheet()) Row(sb, label, value);

            string matches = Matches(data);
            if (matches != null) sb.AppendLine().Append(matches);
            sheetText.text = sb.ToString();
            ShowPreview(data.Category, PartModelLibrarySO.IconOf(data));
            OnPartShown?.Invoke(data.Category, data);
        }

        private static void Row(StringBuilder sb, string label, string value)
            => sb.AppendLine($"<color=#8FB8E8>{label}</color><pos=36%>{value}");

        // Peças do banco que combinam com esta (só onde a compatibilidade é o que mais confunde).
        private string Matches(ComponentDataSO data)
        {
            switch (data)
            {
                case CpuDataSO cpu:
                    return List("Placas-mãe compatíveis", database.GetAll<MotherboardDataSO>().Where(m => m.socket == cpu.socket));
                case MotherboardDataSO board:
                    return List("Processadores compatíveis", database.GetAll<CpuDataSO>().Where(c => c.socket == board.socket));
                case CaseDataSO pcCase:
                    return List("Placas-mãe que cabem", database.GetAll<MotherboardDataSO>().Where(m => pcCase.Fits(m.formFactor)));
                case RamDataSO ram:
                    return List("Placas-mãe compatíveis", database.GetAll<MotherboardDataSO>().Where(m => m.ramType == ram.type));
                case CoolerDataSO cooler:
                    return List("Processadores indicados", database.GetAll<CpuDataSO>().Where(c =>
                        cooler.supportedSockets != null && cooler.supportedSockets.Contains(c.socket) && c.tdp <= cooler.tdpRating));
                default:
                    return null;
            }
        }

        private static string List(string title, IEnumerable<ComponentDataSO> parts)
        {
            var names = parts.OrderBy(p => p.price).Select(p => p.DisplayName).ToList();
            return $"<b>{title}</b>\n{(names.Count > 0 ? string.Join(", ", names) : "Nenhum no catálogo")}";
        }

        // Sem ícone: quadrado colorido com a sigla, como nos cards da loja.
        private void ShowPreview(ComponentCategory category, Sprite icon)
        {
            previewImage.gameObject.SetActive(!Uses3DPreview);
            previewImage.sprite = icon;
            previewImage.preserveAspect = icon != null;
            previewImage.color = icon != null ? Color.white : PartFactory.ColorOf(category);
            previewLabel.gameObject.SetActive(icon == null);
            previewLabel.text = CategoryLabels.Short(category);
        }
    }
}

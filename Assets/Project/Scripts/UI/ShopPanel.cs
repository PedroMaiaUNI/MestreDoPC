using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MestreDoPC
{
    public class ShopPanel : MonoBehaviour
    {
        [SerializeField] private ComponentDatabaseSO database;
        [SerializeField] private GameObject window;
        [SerializeField] private Transform tabContainer;      
        [SerializeField] private Transform itemContainer;    
        [SerializeField] private Button tabButtonPrefab;
        [SerializeField] private ShopItemCard cardPrefab;
        [SerializeField] private TMP_Text emptyText;        
        [Header("Ajudas por nível")]
        [SerializeField] private TMP_Text explanationText;   // o que é a categoria (inicial e médio)
        [SerializeField] private GameObject filterBar;       // filtros (só no inicial)
        [SerializeField] private Button fitButton;
        [SerializeField] private Button brandButton;
        [SerializeField] private Button priceButton;

        private ComponentCategory current = ComponentCategory.Motherboard;
        private bool onlyFitting = true;
        private bool cheapestFirst = true;
        private string brand;                                // null = todas

        private static readonly Color TabNormal = new Color(0.25f, 0.27f, 0.33f);
        private static readonly Color TabSelected = new Color(0.20f, 0.55f, 0.95f);

        private readonly List<ShopItemCard> cards = new List<ShopItemCard>();
        private readonly Dictionary<ComponentCategory, Button> tabs = new Dictionary<ComponentCategory, Button>();

        private ManualPanel manual;
        private int partCount;

        private void Start()
        {
            manual = FindObjectOfType<ManualPanel>(true);
            if (!ValidateReferences()) return; 

            foreach (ComponentCategory c in Enum.GetValues(typeof(ComponentCategory)))
            {
                if (c == ComponentCategory.Case && !BuildManager.UsesCase) continue;   // Manutenção: PC aberto na bancada
                var category = c; 
                var tab = Instantiate(tabButtonPrefab, tabContainer);
                tab.name = "Tab_" + category;
                tab.GetComponentInChildren<TMP_Text>().text = CategoryLabels.Of(category);
                tab.onClick.AddListener(() => ShowCategory(category));
                tabs[category] = tab;
            }

            explanationText.gameObject.SetActive(DifficultyRules.ShowPartExplanations);
            filterBar.SetActive(DifficultyRules.ShowShopFilters);
            fitButton.onClick.AddListener(() => { onlyFitting = !onlyFitting; ShowCategory(current); });
            priceButton.onClick.AddListener(() => { cheapestFirst = !cheapestFirst; ShowCategory(current); });
            brandButton.onClick.AddListener(NextBrand);

            BudgetManager.Instance.OnChanged += RefreshAffordability;
            BuildManager.Instance.OnBuildChanged += HandleBuildChanged;
            TrayManager.Instance.OnChanged += HandleTrayChanged;
            ShowCategory(ComponentCategory.Motherboard);
            window.SetActive(false);
        }

        private void OnDestroy()
        {
            if (BudgetManager.Instance != null) BudgetManager.Instance.OnChanged -= RefreshAffordability;
            if (BuildManager.Instance != null) BuildManager.Instance.OnBuildChanged -= HandleBuildChanged;
            if (TrayManager.Instance != null) TrayManager.Instance.OnChanged -= HandleTrayChanged;
        }

        public bool IsOpen => window.activeSelf;

        // Botões Loja e X. Na montagem quem manda é o WorkshopFlow (loja e bancada são etapas).
        public void Toggle()
        {
            if (WorkshopFlow.Instance != null) WorkshopFlow.Instance.ToggleShop();
            else SetOpen(!window.activeSelf);
        }

        public void SetOpen(bool open)
        {
            window.SetActive(open);
            if (window.activeSelf) ShowCategory(current);   // o filtro acompanha o que já foi comprado
            Debug.Log($"[Loja] Janela {(window.activeSelf ? "ABERTA" : "FECHADA")}");
        }

        private bool ValidateReferences()
        {
            bool ok = true;

            void Check(UnityEngine.Object field, string fieldName)
            {
                if (field != null) return;
                Debug.LogError($"ShopPanel: o campo '{fieldName}' não está atribuído no Inspector.", this);
                ok = false;
            }

            Check(database, "Database");
            Check(window, "Window");
            Check(tabContainer, "Tab Container");
            Check(itemContainer, "Item Container");
            Check(tabButtonPrefab, "Tab Button Prefab");
            Check(cardPrefab, "Card Prefab");
            Check(explanationText, "Explanation Text");
            Check(filterBar, "Filter Bar");
            Check(fitButton, "Fit Button");
            Check(brandButton, "Brand Button");
            Check(priceButton, "Price Button");

            if (BudgetManager.Instance == null)
            {
                Debug.LogError("ShopPanel: não existe BudgetManager na cena. Adicione o componente ao objeto [Workshop].", this);
                ok = false;
            }
            if (TrayManager.Instance == null)
            {
                Debug.LogError("ShopPanel: não existe TrayManager na cena. Adicione o componente ao objeto [Workshop].", this);
                ok = false;
            }
            return ok;
        }

        // L abre e fecha a loja; com ela aberta, 1 a 8 trocam a categoria.
        private void Update()
        {
            if (Time.timeScale == 0f || tabs.Count == 0 || (manual != null && manual.IsOpen)) return;
            if (Input.GetKeyDown(KeyCode.L)) Toggle();
            if (!window.activeSelf) return;
            for (int i = 0; i < tabs.Count; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
                    ShowCategory((ComponentCategory)i);
        }

        private void HandleBuildChanged(PcBuild build, CompatibilityReport report) => RefreshFit();

        // Devolver uma peça pode liberar outras no filtro "Só compatíveis". Comprar não muda a categoria aberta.
        private void HandleTrayChanged()
        {
            int count = TrayManager.Instance.Parts.Count;
            if (count < partCount) RefreshFit();
            partCount = count;
        }

        private void RefreshFit()
        {
            if (window.activeSelf && DifficultyRules.ShowShopFilters && onlyFitting) ShowCategory(current);
        }

        // Todas > marca 1 > marca 2 > ... > todas
        private void NextBrand()
        {
            var brands = BrandsOf(current);
            int next = brand == null ? 0 : brands.IndexOf(brand) + 1;
            brand = next < brands.Count ? brands[next] : null;
            ShowCategory(current);
        }

        private List<string> BrandsOf(ComponentCategory category)
            => database.GetByCategory(category).Where(d => d.soldSeparately).Select(d => d.brand).Distinct().OrderBy(b => b).ToList();

        private IEnumerable<ComponentDataSO> ApplyFilters(IEnumerable<ComponentDataSO> items)
        {
            if (!DifficultyRules.ShowShopFilters) return items.OrderBy(d => d.price);
            if (brand != null) items = items.Where(d => d.brand == brand);
            if (onlyFitting)
            {
                var owned = PartFitFilter.CurrentParts();
                items = items.Where(d => PartFitFilter.Fits(owned, d));
            }
            return cheapestFirst ? items.OrderBy(d => d.price) : items.OrderByDescending(d => d.price);
        }

        private void RefreshFilterLabels()
        {
            SetLabel(fitButton, onlyFitting ? "Só compatíveis" : "Todas as peças", onlyFitting);
            SetLabel(brandButton, brand ?? "Todas as marcas", brand != null);
            SetLabel(priceButton, cheapestFirst ? "Menor preço" : "Maior preço", !cheapestFirst);
        }

        private static void SetLabel(Button button, string text, bool active)
        {
            button.GetComponentInChildren<TMP_Text>(true).text = text;
            button.image.color = active ? TabSelected : TabNormal;
        }

        private void ShowCategory(ComponentCategory category)
        {
            if (category != current) brand = null;   // cada categoria tem as suas marcas
            current = category;
            explanationText.text = $"{CategoryInfo.Role(category)}\n<color=#8FB8E8>{CategoryInfo.Tip(category)}</color>";
            RefreshFilterLabels();

            foreach (var c in cards) if (c != null) Destroy(c.gameObject);
            cards.Clear();

            foreach (var kv in tabs)
                kv.Value.image.color = kv.Key == category ? TabSelected : TabNormal;

            var items = ApplyFilters(database.GetByCategory(category).Where(d => d.soldSeparately)).ToList();
            foreach (var data in items)
            {
                var card = Instantiate(cardPrefab, itemContainer);
                card.Setup(data, OnBuy);
                cards.Add(card);
            }

            if (emptyText != null)
            {
                emptyText.gameObject.SetActive(items.Count == 0);
                emptyText.text = DifficultyRules.ShowShopFilters ? "Nenhuma peça com esses filtros" : "Nenhum item nesta categoria";
            }
            RefreshAffordability();
        }

        private void RefreshAffordability()
        {
            foreach (var c in cards)
                if (c != null) c.Refresh(BudgetManager.Instance.CanAfford(c.Data.price));
        }

        private static bool IsMatchOver =>
            (MissionSession.Instance != null && MissionSession.Instance.Finished) ||
            (MaintenanceSession.Instance != null && MaintenanceSession.Instance.Finished);

        private void OnBuy(ComponentDataSO data)
        {
            if (IsMatchOver) return;
            if (!BudgetManager.Instance.CanAfford(data.price))
            {
                Say("Orçamento insuficiente.");
                AudioManager.Play(Sfx.Error);
                return;
            }

            var part = TrayManager.Instance.Spawn(data);
            if (part == null)
            {
                Say("Não foi possível criar a peça (veja o Console).");
                return;
            }

            part.PurchasePrice = data.price;
            BudgetManager.Instance.TryPurchase(data.price);
            AudioManager.Play(Sfx.Purchase);

            string extra = "";
            if (data is CpuDataSO cpu && cpu.bundledCooler != null)
            {
                var gift = TrayManager.Instance.Spawn(cpu.bundledCooler);
                if (gift != null)
                {
                    gift.IsBundled = true;
                    gift.PurchasePrice = 0;
                    part.BundledChild = gift;              // sai junto se a CPU for devolvida
                    extra = $" Acompanha: {cpu.bundledCooler.DisplayName}.";
                }
            }

            Say($"{data.DisplayName} comprado.{extra} Comprou sem querer? Pegue a peça e solte em Devolver.");
        }

        private static void Say(string message)
        {
            if (WorkshopHUD.Instance != null) WorkshopHUD.Instance.ShowMessage(message);
        }

        [ContextMenu("Debug: comprar o 1º item da aba atual")]
        private void DebugBuyFirst()
        {
            if (cards.Count == 0) { Debug.LogWarning("Nenhum card visível (dê Play antes)."); return; }
            OnBuy(cards[0].Data);
        }
    }
}

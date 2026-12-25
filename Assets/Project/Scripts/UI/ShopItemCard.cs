using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MestreDoPC
{
    public class ShopItemCard : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text iconLabel;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text specsText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private Button buyButton;
        [SerializeField] private TMP_Text descriptionText;   // explicação da peça (níveis com ajuda)
        [SerializeField] private LayoutElement layout;
        [SerializeField] private float heightWithDescription = 178f;

        public ComponentDataSO Data { get; private set; }

        public void Setup(ComponentDataSO data, Action<ComponentDataSO> onBuy)
        {
            Data = data;
            nameText.text = data.DisplayName;
            specsText.text = data.SpecsSummary;
            priceText.text = $"R$ {data.price:N0}";

            bool explain = DifficultyRules.ShowPartExplanations && !string.IsNullOrEmpty(data.description);
            descriptionText.gameObject.SetActive(explain);
            if (explain)
            {
                descriptionText.text = data.description;
                layout.minHeight = layout.preferredHeight = heightWithDescription;
            }

            var icon = PartModelLibrarySO.IconOf(data);
            if (icon != null)
            {
                iconImage.sprite = icon;
                iconImage.preserveAspect = true;
                iconImage.color = Color.white;
                iconLabel.gameObject.SetActive(false);
            }
            else
            {
                // Placeholder: quadrado colorido + sigla da categoria
                iconImage.sprite = null;
                iconImage.color = PartFactory.ColorOf(data.Category);
                iconLabel.text = CategoryLabels.Short(data.Category);
                iconLabel.gameObject.SetActive(true);
            }

            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(() => onBuy(data));
        }

        public void Refresh(bool canAfford) => buyButton.interactable = canAfford;
    }
}

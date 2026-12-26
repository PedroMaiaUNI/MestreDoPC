using TMPro;
using UnityEngine;

namespace MestreDoPC
{
    public class BudgetHUD : MonoBehaviour
    {
        [SerializeField] private TMP_Text budgetText;

        private void Start()
        {
            BudgetManager.Instance.OnChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (BudgetManager.Instance != null) BudgetManager.Instance.OnChanged -= Refresh;
        }

        private void Refresh()
        {
            var b = BudgetManager.Instance;
            var mission = MissionSession.Instance != null ? MissionSession.Instance.Mission : null;
            if (mission != null && mission.preferences.Contains(ClientPreference.Economy))
            {
                // Pedido de economia: o que vale é o limite do cliente, não o orçamento todo.
                int limit = ClientWishes.EconomyLimit(mission);
                string color = b.Spent > limit ? "#FF8888" : "#7AE68C";
                budgetText.text = $"Saldo: R$ {b.Remaining:N0}   (<color={color}>gasto R$ {b.Spent:N0}, limite do cliente R$ {limit:N0}</color>)";
                return;
            }
            budgetText.text = $"Saldo: R$ {b.Remaining:N0}   (gasto R$ {b.Spent:N0} de R$ {b.Total:N0})";
        }
    }
}

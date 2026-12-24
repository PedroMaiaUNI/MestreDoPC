using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC{
    [CreateAssetMenu(menuName = "MestreDoPC/Components/PSU")]
    public class PsuDataSO : ComponentDataSO
    {
        public int wattage;
        public string certification;

        public override ComponentCategory Category => ComponentCategory.Psu;
        public override string SpecsSummary => $"{wattage} W • {certification}";

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Potência", $"{wattage} W");
            yield return ("Certificação", string.IsNullOrEmpty(certification) ? "Sem certificação" : certification);
        }
    }
}

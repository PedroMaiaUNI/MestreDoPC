using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC{
[CreateAssetMenu(menuName = "MestreDoPC/Components/RAM")]
    public class RamDataSO : ComponentDataSO
    {
        public RamType type;
        public int capacityGB;   // por módulo
        public int speedMhz;

        public override ComponentCategory Category => ComponentCategory.Ram;
        public override string SpecsSummary => $"{type} • {capacityGB} GB • {speedMhz} MHz";

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Tipo", type.ToString());
            yield return ("Capacidade por módulo", $"{capacityGB} GB");
            yield return ("Velocidade", $"{speedMhz} MHz");
        }
    }
}

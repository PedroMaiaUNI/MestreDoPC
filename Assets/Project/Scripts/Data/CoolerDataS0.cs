using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC{
    [CreateAssetMenu(menuName = "MestreDoPC/Components/Cooler")]
    public class CoolerDataSO : ComponentDataSO
    {
        public CoolerType type;
        public SocketType[] supportedSockets;
        public int tdpRating;

        public override ComponentCategory Category => ComponentCategory.Cooler;
        public override string SpecsSummary => $"{type} • até {tdpRating} W • " + string.Join("/", supportedSockets ?? System.Array.Empty<SocketType>());

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Tipo", type == CoolerType.Air ? "A ar" : "Líquido (water cooler)");
            yield return ("Dissipa até", $"{tdpRating} W");
            yield return ("Soquetes", supportedSockets != null ? string.Join(", ", supportedSockets) : "-");
        }
    }
}

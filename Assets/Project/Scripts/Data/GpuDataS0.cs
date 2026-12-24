using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC{

    [CreateAssetMenu(menuName = "MestreDoPC/Components/GPU")]
    public class GpuDataSO : ComponentDataSO
    {
        public int tdp;
        public int vramGB;

        public override ComponentCategory Category => ComponentCategory.Gpu;
        public override string SpecsSummary => $"{vramGB} GB VRAM • {tdp} W";

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Memória de vídeo", $"{vramGB} GB");
            yield return ("Consumo (TDP)", $"{tdp} W");
        }
    }
}

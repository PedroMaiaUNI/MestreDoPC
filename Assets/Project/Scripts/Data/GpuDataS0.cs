using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC{

    [CreateAssetMenu(menuName = "MestreDoPC/Components/GPU")]
    public class GpuDataSO : ComponentDataSO
    {
        public int tdp;
        public int vramGB;
        [Range(0, 100), Tooltip("Desempenho aproximado, comparado à melhor peça do jogo (100).")]
        public int performance;

        public override ComponentCategory Category => ComponentCategory.Gpu;
        public override string SpecsSummary => $"Desempenho {performance} • {vramGB} GB VRAM • {tdp} W";

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Desempenho", $"{performance} de 100");
            yield return ("Memória de vídeo", $"{vramGB} GB");
            yield return ("Consumo (TDP)", $"{tdp} W");
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    [CreateAssetMenu(menuName = "MestreDoPC/Components/CPU")]
    public class CpuDataSO : ComponentDataSO
    {
        public SocketType socket;
        public int tdp;
        public int cores;
        public int threads;
        public bool hasIntegratedGraphics;
        [Range(0, 100), Tooltip("Desempenho aproximado, comparado à melhor peça do jogo (100).")]
        public int performance;

        public override ComponentCategory Category => ComponentCategory.Cpu;
        public CoolerDataSO bundledCooler;

        [Header("Vídeo integrado (só vale se hasIntegratedGraphics estiver marcado)")]
        public string integratedGpuName;
        public int integratedVramGB = 1;
        [Range(0, 100), Tooltip("Na mesma escala das placas de vídeo.")]
        public int integratedPerformance;

        public override string SpecsSummary => $"Desempenho {performance} • {socket} • {cores}C/{threads}T • {tdp} W"
            + (hasIntegratedGraphics
                ? " • com vídeo integrado"
                : " • sem vídeo integrado")
            + (bundledCooler != null ? " • cooler incluso" : " • sem cooler");

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Desempenho", $"{performance} de 100");
            yield return ("Soquete", socket.ToString());
            yield return ("Núcleos / threads", $"{cores} / {threads}");
            yield return ("Consumo (TDP)", $"{tdp} W");
            yield return ("Vídeo integrado", hasIntegratedGraphics ? (string.IsNullOrEmpty(integratedGpuName) ? "Sim" : $"{integratedGpuName} ({integratedVramGB} GB)") : "Não: precisa de placa de vídeo");
            yield return ("Cooler incluso", bundledCooler != null ? bundledCooler.DisplayName : "Não");
        }
    }
}

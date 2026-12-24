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

        public override ComponentCategory Category => ComponentCategory.Cpu;
        public CoolerDataSO bundledCooler;

        [Header("Vídeo integrado (só vale se hasIntegratedGraphics estiver marcado)")]
        public string integratedGpuName;
        public int integratedVramGB = 1;

        public override string SpecsSummary => $"{socket} • {cores}C/{threads}T • {tdp} W"
            + (hasIntegratedGraphics
                ? $" • vídeo integrado: {(string.IsNullOrEmpty(integratedGpuName) ? "sim" : integratedGpuName)}"
                : " • sem vídeo integrado")
            + (bundledCooler != null ? $" • inclui cooler {bundledCooler.model}" : " • sem cooler");

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Soquete", socket.ToString());
            yield return ("Núcleos / threads", $"{cores} / {threads}");
            yield return ("Consumo (TDP)", $"{tdp} W");
            yield return ("Vídeo integrado", hasIntegratedGraphics ? (string.IsNullOrEmpty(integratedGpuName) ? "Sim" : $"{integratedGpuName} ({integratedVramGB} GB)") : "Não: precisa de placa de vídeo");
            yield return ("Cooler incluso", bundledCooler != null ? bundledCooler.DisplayName : "Não");
        }
    }
}

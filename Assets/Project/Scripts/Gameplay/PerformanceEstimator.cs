using System.Linq;
using UnityEngine;

namespace MestreDoPC
{
    // Desempenho esperado do PC (GDD 2.1.3 e 4.3): índice de 0 a 100 para a finalidade do cliente.
    // Cada peça tem um índice de 0 a 100, e a finalidade decide o peso de cada uma.
    public static class PerformanceEstimator
    {
        public struct Estimate
        {
            public int index;
            public ClientPurpose purpose;
            public string weakest;   // peça que mais segura o desempenho nesta finalidade
        }

        public static Estimate Of(PcBuild b, ClientPurpose purpose)
        {
            var (cpuWeight, gpuWeight, ramWeight, storageWeight) = WeightsOf(purpose);
            var items = new[]
            {
                (name: "processador", index: b.cpu != null ? b.cpu.performance : 0, weight: cpuWeight),
                (name: "vídeo", index: VideoIndex(b), weight: gpuWeight),
                (name: "memória", index: RamIndex(b), weight: ramWeight),
                (name: "armazenamento", index: StorageIndex(b), weight: storageWeight)
            };
            return new Estimate
            {
                index = Mathf.RoundToInt(items.Sum(i => i.index * i.weight)),
                purpose = purpose,
                weakest = items.OrderByDescending(i => (100 - i.index) * i.weight).First().name
            };
        }

        // O que o cliente percebe no uso.
        public static string Describe(ClientPurpose purpose, int index) => purpose switch
        {
            ClientPurpose.Gaming =>
                index >= 75 ? "Roda jogos pesados em 1440p com qualidade alta." :
                index >= 55 ? "Roda jogos pesados em Full HD com qualidade alta." :
                index >= 40 ? "Roda bem em Full HD, reduzindo a qualidade nos jogos mais pesados." :
                              "Indicado para jogos leves e competitivos.",
            ClientPurpose.Editing =>
                index >= 75 ? "Edita em 4K e renderiza projetos grandes com folga." :
                index >= 55 ? "Edita em Full HD com folga e dá conta de projetos em 4K." :
                index >= 40 ? "Edita em Full HD, com alguma espera na hora de renderizar." :
                              "Serve para edições simples e curtas.",
            _ =>
                index >= 70 ? "Sobra desempenho para programas pesados e muitas tarefas ao mesmo tempo." :
                index >= 50 ? "Trabalha com vários programas abertos sem travar." :
                index >= 35 ? "Atende bem a navegação, documentos e aulas online." :
                              "Dá conta de tarefas simples, uma de cada vez."
        };

        private static (float cpu, float gpu, float ram, float storage) WeightsOf(ClientPurpose purpose) => purpose switch
        {
            ClientPurpose.Gaming  => (0.25f, 0.60f, 0.10f, 0.05f),
            ClientPurpose.Editing => (0.40f, 0.25f, 0.25f, 0.10f),
            ClientPurpose.Work    => (0.45f, 0.05f, 0.30f, 0.20f),
            _                     => (0.35f, 0.05f, 0.30f, 0.30f)
        };

        private static int VideoIndex(PcBuild b)
            => b.gpu != null ? b.gpu.performance : b.UsesIntegratedGraphics ? b.cpu.integratedPerformance : 0;

        private static int RamIndex(PcBuild b)
        {
            if (b.ram == null) return 0;
            int total = b.ram.capacityGB * b.ramQuantity;
            int index = total >= 64 ? 100 : total >= 32 ? 90 : total >= 16 ? 70 : total >= 8 ? 40 : 15;
            return b.ramQuantity >= 2 ? index : index - 10;   // um módulo só: metade da velocidade
        }

        // O sistema fica no disco mais rápido.
        private static int StorageIndex(PcBuild b)
            => b.storage.Select(s => s.type == StorageType.NVMe ? 100 : s.type == StorageType.HDD ? 20 : 80).DefaultIfEmpty(0).Max();
    }
}

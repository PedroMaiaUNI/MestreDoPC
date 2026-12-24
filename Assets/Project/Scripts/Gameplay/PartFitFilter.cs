using System.Collections.Generic;
using System.Linq;

namespace MestreDoPC
{
    // Diz se uma peça da loja combina com o que o jogador já tem (instalado ou comprado).
    // Usa as mesmas regras do CompatibilityChecker, para o filtro nunca discordar da bancada.
    public static class PartFitFilter
    {
        // Peças de referência: a instalada em cada categoria; se não houver, a última comprada.
        public static PcBuild CurrentParts()
        {
            var installed = BuildManager.Instance != null ? BuildManager.Instance.Build : new PcBuild();
            var owned = Copy(installed);
            owned.requiresCase = BuildManager.UsesCase;
            if (TrayManager.Instance == null) return owned;

            var bought = TrayManager.Instance.Parts.Where(p => p != null && p.CurrentSlot == null).Select(p => p.Data).ToList();
            if (owned.motherboard == null) owned.motherboard = bought.OfType<MotherboardDataSO>().LastOrDefault();
            if (owned.cpu == null) owned.cpu = bought.OfType<CpuDataSO>().LastOrDefault();
            if (owned.gpu == null) owned.gpu = bought.OfType<GpuDataSO>().LastOrDefault();
            if (owned.storage.Count == 0) owned.storage.AddRange(bought.OfType<StorageDataSO>());
            if (owned.psu == null) owned.psu = bought.OfType<PsuDataSO>().LastOrDefault();
            if (owned.cooler == null) owned.cooler = bought.OfType<CoolerDataSO>().LastOrDefault();
            if (owned.pcCase == null) owned.pcCase = bought.OfType<CaseDataSO>().LastOrDefault();
            if (owned.ram == null)
            {
                owned.ram = bought.OfType<RamDataSO>().LastOrDefault();
                owned.ramQuantity = 1;
            }
            return owned;
        }

        // Conflitos entre TODAS as peças que o jogador tem (instaladas e na bandeja).
        // Testa cada par (e a fonte contra o consumo total), então acha a peça errada mesmo que ela sobre na bandeja.
        public static List<string> OwnedConflicts()
        {
            var messages = new List<string>();
            if (TrayManager.Instance == null) return messages;

            var owned = TrayManager.Instance.Parts.Where(p => p != null).Select(p => p.Data).Distinct().ToList();
            var boards = owned.OfType<MotherboardDataSO>().ToList();
            var cpus = owned.OfType<CpuDataSO>().ToList();
            var rams = owned.OfType<RamDataSO>().ToList();
            var gpus = owned.OfType<GpuDataSO>().ToList();
            var coolers = owned.OfType<CoolerDataSO>().ToList();

            void Collect(PcBuild b)
            {
                foreach (var i in CompatibilityChecker.Validate(b).Issues)
                    if (i.Severity == IssueSeverity.Error && !messages.Contains(i.Message)) messages.Add(i.Message);
            }

            foreach (var m in boards)
            {
                foreach (var c in cpus) Collect(New(motherboard: m, cpu: c));
                foreach (var r in rams) Collect(New(motherboard: m, ram: r));
                foreach (var k in coolers) Collect(New(motherboard: m, cooler: k));
                foreach (var a in owned.OfType<CaseDataSO>()) Collect(New(motherboard: m, pcCase: a));
            }
            foreach (var c in cpus)
                foreach (var k in coolers)
                    if (!SocketsMatch(k, c)) messages.Add($"O cooler {k.DisplayName} não serve no soquete {c.socket}.");
            if (rams.Count > 1) messages.Add("Há memórias diferentes: use módulos iguais.");

            var hungriestCpu = cpus.OrderByDescending(c => c.tdp).FirstOrDefault();
            var hungriestGpu = gpus.OrderByDescending(g => g.tdp).FirstOrDefault();
            foreach (var p in owned.OfType<PsuDataSO>())
                Collect(New(cpu: hungriestCpu, gpu: hungriestGpu, psu: p));
            return messages;
        }

        private static PcBuild New(MotherboardDataSO motherboard = null, CpuDataSO cpu = null, RamDataSO ram = null,
                                   GpuDataSO gpu = null, PsuDataSO psu = null, CoolerDataSO cooler = null,
                                   CaseDataSO pcCase = null)
            => new PcBuild
            {
                motherboard = motherboard, cpu = cpu, ram = ram, gpu = gpu, psu = psu, cooler = cooler, pcCase = pcCase
            };

        private static bool SocketsMatch(CoolerDataSO cooler, CpuDataSO cpu)
            => cooler.supportedSockets != null && cooler.supportedSockets.Contains(cpu.socket);

        // Compara os erros com e sem a peça: só reprova o que ela mesma causaria.
        public static bool Fits(PcBuild owned, ComponentDataSO candidate)
        {
            var without = Copy(owned);
            var with = Copy(owned);
            switch (candidate)
            {
                case MotherboardDataSO m: without.motherboard = null; with.motherboard = m; break;
                case CpuDataSO c:         without.cpu = null; with.cpu = c; break;
                case RamDataSO r:         without.ram = null; with.ram = r; with.ramQuantity = 1; break;
                case GpuDataSO g:         without.gpu = null; with.gpu = g; break;
                case PsuDataSO p:         without.psu = null; with.psu = p; break;
                case CoolerDataSO k:      without.cooler = null; with.cooler = k; break;
                case CaseDataSO a:        without.pcCase = null; with.pcCase = a; break;
                default:                  return true;   // armazenamento: sempre encaixa
            }

            // Sem placa-mãe ainda, o CompatibilityChecker não compara cooler e processador.
            if (with.motherboard == null && with.cooler != null && with.cpu != null &&
                (candidate is CoolerDataSO || candidate is CpuDataSO) && !SocketsMatch(with.cooler, with.cpu))
                return false;

            return Errors(with) <= Errors(without);
        }

        private static int Errors(PcBuild b)
            => CompatibilityChecker.Validate(b).Issues.Count(i => i.Severity == IssueSeverity.Error);

        private static PcBuild Copy(PcBuild b) => new PcBuild
        {
            motherboard = b.motherboard, cpu = b.cpu, ram = b.ram, ramQuantity = b.ramQuantity,
            gpu = b.gpu, psu = b.psu, cooler = b.cooler, storage = b.storage.ToList(),
            pcCase = b.pcCase, requiresCase = b.requiresCase
        };
    }
}

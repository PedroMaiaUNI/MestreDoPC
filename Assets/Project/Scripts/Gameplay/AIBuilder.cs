using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MestreDoPC
{
    public static class AIBuilder
    {
        public static PcBuild Build(ComponentDatabaseSO db, MissionDataSO mission, AIProfileSO profile,
                                    float aiTime, int minAttempts = 3000, int wanted = 30, int maxAttempts = 15000)
        {
            // Só entram peças que atendem aos requisitos: montagem que não cumpre o pedido não pontua.
            var cpus = db.GetAll<CpuDataSO>().Where(c => c.cores >= mission.minCores).ToList();
            var mobos = db.GetAll<MotherboardDataSO>().ToList();
            var rams = db.GetAll<RamDataSO>().ToList();
            var storages = db.GetAll<StorageDataSO>().Where(s => s.capacityGB >= mission.minStorageGB).ToList();
            var gpus = db.GetAll<GpuDataSO>().Where(g => g.vramGB >= mission.minGpuVramGB).ToList();
            var psus = db.GetAll<PsuDataSO>().ToList();
            var coolers = db.GetAll<CoolerDataSO>().ToList();
            var cases = db.GetAll<CaseDataSO>().ToList();

            var found = new List<(PcBuild build, int score)>();
            var seen = new HashSet<string>();

            for (int i = 0; i < maxAttempts; i++)
            {
                if (i >= minAttempts && found.Count >= wanted) break;

                var b = RandomBuild(cpus, mobos, rams, storages, gpus, psus, coolers, cases);
                if (b == null || b.TotalPrice > mission.budget) continue;
                if (!seen.Add(Key(b))) continue; // não repete a mesma montagem

                var report = CompatibilityChecker.Validate(b);
                if (report.HasErrors || CompatibilityChecker.MissingParts(b).Length > 0) continue;

                var result = ScoreCalculator.Calculate(mission, b, report, b.TotalPrice, aiTime, 0);
                if (result.success) found.Add((b, result.Total));
            }
            if (found.Count == 0) return null;

            found.Sort((x, y) => y.score.CompareTo(x.score)); // melhor primeiro
            int last = found.Count - 1;
            int lo = Mathf.FloorToInt(profile.rankMin * last);
            int hi = Mathf.Max(lo, Mathf.FloorToInt(profile.rankMax * last));
            return found[Random.Range(lo, hi + 1)].build;
        }

        public static List<string> Describe(PcBuild b)
        {
            var list = new List<string>
            {
                $"Gabinete: {b.pcCase.DisplayName}",
                $"Placa-mãe: {b.motherboard.DisplayName}",
                $"CPU: {b.cpu.DisplayName}",
                $"Memória: {(b.ramQuantity > 1 ? b.ramQuantity + "× " : "")}{b.ram.DisplayName}"
            };
            foreach (var s in b.storage) list.Add($"Armazenamento: {s.DisplayName}");
            if (b.gpu != null) list.Add($"GPU: {b.gpu.DisplayName}");
            else if (b.UsesIntegratedGraphics) list.Add($"Vídeo: {b.VideoDescription}");
            list.Add($"Fonte: {b.psu.DisplayName}");
            list.Add($"Cooler: {b.cooler.DisplayName}");
            return list;
        }

        private static PcBuild RandomBuild(List<CpuDataSO> cpus, List<MotherboardDataSO> mobos, List<RamDataSO> rams,
                                           List<StorageDataSO> storages, List<GpuDataSO> gpus,
                                           List<PsuDataSO> psus, List<CoolerDataSO> coolers,
                                           List<CaseDataSO> cases)
        {
            var cpu = Pick(cpus);
            if (cpu == null) return null;

            var mb = Pick(mobos.Where(m => m.socket == cpu.socket).ToList());
            if (mb == null) return null;

            var ram = Pick(rams.Where(r => r.type == mb.ramType).ToList());
            var coolerOptions = coolers.Where(c => c.soldSeparately && c.supportedSockets != null &&
                                       c.supportedSockets.Contains(cpu.socket)).ToList();
            if (cpu.bundledCooler != null) coolerOptions.Add(cpu.bundledCooler);
            var cooler = Pick(coolerOptions);
            var storage = Pick(storages);
            var psu = Pick(psus);
            var pcCase = Pick(cases.Where(c => c.Fits(mb.formFactor)).ToList());
            if (pcCase == null || ram == null || cooler == null || storage == null || psu == null) return null;

            var b = new PcBuild
            {
                motherboard = mb, cpu = cpu, ram = ram,
                ramQuantity = Random.Range(1, mb.ramSlots + 1),
                psu = psu, cooler = cooler,
                pcCase = pcCase, requiresCase = true
            };
            b.storage.Add(storage);

            if (!cpu.hasIntegratedGraphics || Random.value < 0.5f) b.gpu = Pick(gpus);
            return b;
        }

        private static T Pick<T>(IList<T> list) where T : class
            => list.Count == 0 ? null : list[Random.Range(0, list.Count)];

        private static string Key(PcBuild b)
            => $"{b.motherboard.id}|{b.cpu.id}|{b.ram.id}x{b.ramQuantity}|" +
               $"{string.Join(",", b.storage.Select(s => s.id))}|{(b.gpu != null ? b.gpu.id : "-")}|{b.psu.id}|{b.cooler.id}|{b.pcCase.id}";
    }
}

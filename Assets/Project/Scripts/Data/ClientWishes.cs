using System.Collections.Generic;
using System.Linq;

namespace MestreDoPC
{
    // Para que o PC vai ser usado (GDD 1.1).
    public enum ClientPurpose { GeneralUse, Work, Gaming, Editing }

    // O que o cliente gostaria de ter além dos requisitos mínimos.
    public enum ClientPreference { Economy, DualChannel, StrongCooling, PowerHeadroom }

    // Traduz finalidade e preferências em textos e em critérios da nota.
    public static class ClientWishes
    {
        private const float EconomyShare = 0.9f;      // "economizar" = usar até 90% do orçamento
        private const float CoolingFactor = 1.5f;     // cooler que dissipa 1,5x o TDP da CPU
        private const float PowerFactor = 1.5f;       // fonte com 1,5x o consumo estimado

        public static string NameOf(ClientPurpose p) => p switch
        {
            ClientPurpose.Work    => "trabalho",
            ClientPurpose.Gaming  => "jogos",
            ClientPurpose.Editing => "edição e criação",
            _                     => "uso geral"
        };

        public static string NameOf(ClientPreference p) => p switch
        {
            ClientPreference.Economy       => "economizar (gastar até 90% do orçamento)",
            ClientPreference.DualChannel   => "memória em dois módulos iguais",
            ClientPreference.StrongCooling => "refrigeração reforçada (cooler com folga)",
            ClientPreference.PowerHeadroom => "fonte com folga para upgrades",
            _                              => p.ToString()
        };

        private static string PurposeCriterion(ClientPurpose p) => p == ClientPurpose.Gaming
            ? "a placa de vídeo deve ser a peça mais cara"
            : "o armazenamento deve ser SSD";

        public static string Summary(MissionDataSO m)
        {
            string text = $"Finalidade: {NameOf(m.purpose)} ({PurposeCriterion(m.purpose)}).";
            if (m.preferences.Count > 0)
                text += $" Preferência: {string.Join("; ", m.preferences.Select(NameOf))}.";
            return text;
        }

        // Sempre devolve pelo menos um critério (a finalidade).
        public static List<(string label, bool ok)> Check(MissionDataSO m, PcBuild b)
        {
            var list = new List<(string label, bool ok)>
            {
                ($"Finalidade ({NameOf(m.purpose)}): {PurposeCriterion(m.purpose)}", FitsPurpose(m.purpose, b))
            };
            foreach (var p in m.preferences) list.Add(("Preferência: " + NameOf(p), Meets(p, m, b)));
            return list;
        }

        private static bool FitsPurpose(ClientPurpose purpose, PcBuild b)
        {
            if (purpose != ClientPurpose.Gaming)
                return b.storage.Any(s => s.type != StorageType.HDD);

            if (b.gpu == null) return false;
            int ram = b.ram != null ? b.ram.price * b.ramQuantity : 0;
            int cooler = b.cooler != null ? b.cooler.price : 0;
            int pcCase = b.pcCase != null ? b.pcCase.price : 0;
            int storage = b.storage.Count > 0 ? b.storage.Max(s => s.price) : 0;
            return new[] { b.cpu.price, b.motherboard.price, ram, storage, b.psu.price, cooler, pcCase }.All(x => x <= b.gpu.price);
        }

        private static bool Meets(ClientPreference preference, MissionDataSO m, PcBuild b)
        {
            switch (preference)
            {
                case ClientPreference.Economy:       return b.TotalPrice <= m.budget * EconomyShare;
                case ClientPreference.DualChannel:   return b.ram != null && b.ramQuantity >= 2;
                case ClientPreference.StrongCooling: return b.cooler != null && b.cpu != null && b.cooler.tdpRating >= b.cpu.tdp * CoolingFactor;
                case ClientPreference.PowerHeadroom: return b.psu != null && b.psu.wattage >= CompatibilityChecker.RequiredWatts(b) * PowerFactor;
                default:                             return true;
            }
        }
    }
}

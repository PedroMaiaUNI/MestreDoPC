using System;
using System.Collections.Generic;
using System.Linq;

namespace MestreDoPC
{
    // Para que o PC vai ser usado (GDD 1.1).
    public enum ClientPurpose { GeneralUse, Work, Gaming, Editing }

    // O que o cliente pede além dos requisitos mínimos. Também é obrigatório para cumprir a missão.
    public enum ClientPreference { Economy, DualChannel, StrongCooling, PowerHeadroom }

    // Traduz finalidade e preferências em textos e em critérios da avaliação.
    public static class ClientWishes
    {
        private const double EconomyShare = 0.9;      // "economizar" = usar até 90% do orçamento
        private const float CoolingFactor = 1.5f;     // cooler que dissipa 1,5x o TDP da CPU
        private const float PowerFactor = 1.5f;       // fonte com 1,5x o consumo estimado

        public static string NameOf(ClientPurpose p) => p switch
        {
            ClientPurpose.Work    => "trabalho",
            ClientPurpose.Gaming  => "jogos",
            ClientPurpose.Editing => "edição e criação",
            _                     => "uso geral"
        };

        // Quanto dá para gastar numa missão com pedido de economia.
        public static int EconomyLimit(MissionDataSO m) => (int)Math.Round(m.budget * EconomyShare);

        private static string NameOf(ClientPreference p, MissionDataSO m) => p switch
        {
            ClientPreference.Economy       => $"economizar (o PC pode custar no máximo R$ {EconomyLimit(m):N0})",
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
                text += $" O cliente também pede: {string.Join("; ", m.preferences.Select(p => NameOf(p, m)))}.";
            return text;
        }

        // Sempre devolve pelo menos um critério (a finalidade).
        public static List<(string label, bool ok)> Check(MissionDataSO m, PcBuild b)
        {
            var list = new List<(string label, bool ok)>
            {
                ($"Finalidade ({NameOf(m.purpose)}): {PurposeCriterion(m.purpose)}", FitsPurpose(m.purpose, b))
            };
            foreach (var p in m.preferences) list.Add(("Pedido extra: " + NameOf(p, m), Meets(p, m, b)));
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
                case ClientPreference.Economy:       return b.TotalPrice <= EconomyLimit(m);
                case ClientPreference.DualChannel:   return b.ram != null && b.ramQuantity >= 2;
                case ClientPreference.StrongCooling: return b.cooler != null && b.cpu != null && b.cooler.tdpRating >= b.cpu.tdp * CoolingFactor;
                case ClientPreference.PowerHeadroom: return b.psu != null && b.psu.wattage >= CompatibilityChecker.RequiredWatts(b) * PowerFactor;
                default:                             return true;
            }
        }
    }
}

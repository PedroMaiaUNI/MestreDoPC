using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    [CreateAssetMenu(menuName = "MestreDoPC/Components/Storage")]
    public class StorageDataSO : ComponentDataSO
    {
        public StorageType type;
        public int capacityGB;

        public override ComponentCategory Category => ComponentCategory.Storage;
        public override string SpecsSummary => $"{type} • {capacityGB} GB";

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Tipo", type == StorageType.HDD ? "HD (disco rígido)" : type == StorageType.NVMe ? "SSD NVMe" : "SSD SATA");
            yield return ("Capacidade", $"{capacityGB} GB");
            yield return ("Onde encaixa", type == StorageType.NVMe ? "Slot M.2 da placa-mãe" : "Baia do gabinete (SATA)");
        }
    }
}

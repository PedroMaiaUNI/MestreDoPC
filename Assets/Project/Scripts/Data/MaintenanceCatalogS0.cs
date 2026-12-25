using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MestreDoPC
{
    [CreateAssetMenu(menuName = "MestreDoPC/Maintenance Catalog")]
    public class MaintenanceCatalogSO : ScriptableObject
    {
        [SerializeField] private List<MaintenanceCaseDataSO> cases = new List<MaintenanceCaseDataSO>();

        public MaintenanceCaseDataSO Pick(Difficulty difficulty)
            => MissionPicker.Pick(All(difficulty), c => c.id);

        // Casos de uma dificuldade, na ordem da seleção de níveis (pelo id).
        public List<MaintenanceCaseDataSO> All(Difficulty difficulty)
            => cases.Where(c => c != null && c.difficulty == difficulty)
                    .OrderBy(c => c.id, System.StringComparer.Ordinal).ToList();

        public MaintenanceCaseDataSO Find(Difficulty difficulty)
            => cases.FirstOrDefault(c => c.difficulty == difficulty);
    }
}

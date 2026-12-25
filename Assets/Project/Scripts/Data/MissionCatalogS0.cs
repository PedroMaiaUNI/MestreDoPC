using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MestreDoPC
{
    [CreateAssetMenu(menuName = "MestreDoPC/Mission Catalog")]
    public class MissionCatalogSO : ScriptableObject
    {
        [SerializeField] private List<MissionDataSO> missions = new List<MissionDataSO>();

        public MissionDataSO Pick(GameMode mode, Difficulty difficulty)
            => MissionPicker.Pick(All(mode, difficulty), m => m.id);

        // Missões de um modo e dificuldade, na ordem da seleção de níveis (pelo id).
        public List<MissionDataSO> All(GameMode mode, Difficulty difficulty)
            => missions.Where(m => m != null && m.mode == mode && m.difficulty == difficulty)
                       .OrderBy(m => m.id, System.StringComparer.Ordinal).ToList();

        public MissionDataSO Find(GameMode mode, Difficulty difficulty)
            => missions.FirstOrDefault(m => m.mode == mode && m.difficulty == difficulty);
    }
}

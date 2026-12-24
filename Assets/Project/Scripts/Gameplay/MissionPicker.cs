using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MestreDoPC
{
    public static class MissionPicker
    {
        private static readonly Dictionary<string, string> lastPicked = new Dictionary<string, string>();
        private static bool repeatNext;

        // Reiniciar a partida: o próximo sorteio devolve a mesma missão.
        public static void RepeatNext() => repeatNext = true;

        public static T Pick<T>(List<T> pool, System.Func<T, string> idOf, string key) where T : class
        {
            bool repeat = repeatNext;
            repeatNext = false;
            if (pool.Count == 0) return null;
            if (repeat && lastPicked.TryGetValue(key, out var previous))
            {
                var same = pool.FirstOrDefault(m => idOf(m) == previous);
                if (same != null) return same;
            }
            if (pool.Count == 1) return pool[0];

            var done = SaveManager.Instance != null ? SaveManager.Instance.Data.completedMissionIds : null;
            var candidates = done == null ? pool : pool.Where(m => !done.Contains(idOf(m))).ToList();
            if (candidates.Count == 0) candidates = pool;

            if (candidates.Count > 1 && lastPicked.TryGetValue(key, out var last))
            {
                var others = candidates.Where(m => idOf(m) != last).ToList();
                if (others.Count > 0) candidates = others;
            }

            var chosen = candidates[Random.Range(0, candidates.Count)];
            lastPicked[key] = idOf(chosen);
            return chosen;
        }
    }
}

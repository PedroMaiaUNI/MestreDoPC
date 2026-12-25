using System;
using System.Collections.Generic;
using System.Linq;

namespace MestreDoPC
{
    public static class MissionPicker
    {
        // Missão escolhida na seleção de níveis. Fica guardada: reiniciar ou jogar de novo repete a mesma.
        public static string SelectedId { get; set; }

        // Sem escolha válida (cena aberta direto no Editor), sorteia uma missão, de preferência ainda não concluída.
        public static T Pick<T>(List<T> pool, Func<T, string> idOf) where T : class
        {
            if (pool.Count == 0) return null;

            var chosen = pool.FirstOrDefault(m => idOf(m) == SelectedId);
            if (chosen == null)
            {
                var pending = pool.Where(m => !LevelProgress.IsCompleted(idOf(m))).ToList();
                if (pending.Count == 0) pending = pool;
                chosen = pending[UnityEngine.Random.Range(0, pending.Count)];
                SelectedId = idOf(chosen);
            }
            return chosen;
        }
    }
}

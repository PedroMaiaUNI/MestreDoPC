using System.Linq;

namespace MestreDoPC
{
    // Níveis desbloqueáveis, contados por modo: concluir missões diferentes de um nível abre o seguinte.
    // No Contra a IA só conta a missão vencida.
    public static class LevelProgress
    {
        public const int RequiredMissions = 2;   // missões diferentes para abrir o próximo nível

        // Sem save (cena aberta fora da Boot) nada fica bloqueado, para facilitar os testes.
        public static bool IsUnlocked(GameMode mode, Difficulty difficulty)
        {
            var save = SaveManager.Instance;
            if (save == null || save.Data.allLevelsUnlocked || difficulty == Difficulty.Easy) return true;

            // Quem já venceu um nível antes de existir o bloqueio continua com ele, e os mais fáceis, abertos.
            for (var d = difficulty; d <= Difficulty.Hard; d++)
                if (CompletedIn(mode, d) > 0) return true;

            var previous = difficulty - 1;
            return CompletedIn(mode, previous) >= RequiredMissions && IsUnlocked(mode, previous);
        }

        // Missões diferentes já concluídas: têm recorde neste nível e estão marcadas como concluídas.
        public static int CompletedIn(GameMode mode, Difficulty difficulty)
        {
            var save = SaveManager.Instance;
            if (save == null) return 0;
            string modeKey = mode.ToString(), difficultyKey = difficulty.ToString();
            return save.Data.records
                .Where(r => r.mode == modeKey && r.difficulty == difficultyKey && save.Data.completedMissionIds.Contains(r.missionId))
                .Select(r => r.missionId).Distinct().Count();
        }

        // Venceu ao menos uma missão no nível mais difícil de cada modo: fim da história.
        public static bool IsMaster =>
            CompletedIn(GameMode.Assembly, Difficulty.Hard) > 0 &&
            CompletedIn(GameMode.AIChallenge, Difficulty.Hard) > 0 &&
            CompletedIn(GameMode.Maintenance, Difficulty.Hard) > 0;

        public static bool IsCompleted(string missionId)
            => SaveManager.Instance != null && SaveManager.Instance.Data.completedMissionIds.Contains(missionId);

        // Melhor nota já salva da missão, ou -1.
        public static int BestScore(GameMode mode, Difficulty difficulty, string missionId)
        {
            if (SaveManager.Instance == null) return -1;
            string modeKey = mode.ToString(), difficultyKey = difficulty.ToString();
            return SaveManager.Instance.Data.records
                .Where(r => r.mode == modeKey && r.difficulty == difficultyKey && r.missionId == missionId)
                .Select(r => r.score).DefaultIfEmpty(-1).Max();
        }

        // Marca a missão e devolve o nome do nível que ela acabou de liberar, ou null.
        // Chamar depois de gravar o recorde.
        public static string Complete(GameMode mode, Difficulty difficulty, string missionId)
        {
            var save = SaveManager.Instance;
            if (save == null) return null;

            bool last = difficulty == Difficulty.Hard;
            bool wasOpen = last || IsUnlocked(mode, difficulty + 1);
            save.MarkMissionCompleted(missionId);
            return !wasOpen && IsUnlocked(mode, difficulty + 1) ? DifficultyNames.Of(mode, difficulty + 1) : null;
        }

        // O que falta para abrir o primeiro nível ainda bloqueado; vazio se todos estiverem abertos.
        public static string Hint(GameMode mode)
        {
            for (var d = Difficulty.Medium; d <= Difficulty.Hard; d++)
            {
                if (IsUnlocked(mode, d)) continue;
                var previous = d - 1;
                string goal = mode == GameMode.AIChallenge ? $"Vença {RequiredMissions} desafios diferentes contra a {DifficultyNames.Of(mode, previous)}"
                            : mode == GameMode.Maintenance ? $"Conclua {RequiredMissions} serviços diferentes no nível {DifficultyNames.Of(mode, previous)}"
                            : $"Conclua {RequiredMissions} encomendas diferentes no nível {DifficultyNames.Of(mode, previous)}";
                return $"{goal} para liberar {(mode == GameMode.AIChallenge ? "a" : "o nível")} {DifficultyNames.Of(mode, d)} ({CompletedIn(mode, previous)} de {RequiredMissions}).";
            }
            return "";
        }
    }
}

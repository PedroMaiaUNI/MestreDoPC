namespace MestreDoPC
{
    public static class DifficultyRules
    {
        private static Difficulty Current =>
            GameManager.Instance != null ? GameManager.Instance.CurrentDifficulty : Difficulty.Easy;

        public static bool ShowHolograms => Current != Difficulty.Hard;      // slot compatível acende ao arrastar
        public static bool ShowLiveIssues => Current == Difficulty.Easy;     // lista de problemas em tempo real
        public static bool ShowInstallFeedback => Current != Difficulty.Hard; // cor, som e aviso de incompatibilidade ao instalar
        public static bool BlockIncompleteBoot => Current == Difficulty.Easy; // avisa que falta peça em vez de falhar a missão
        public static bool ShowShopFilters => Current == Difficulty.Easy;    // filtros da loja
        public static bool ShowPartExplanations => Current != Difficulty.Hard;   // textos da loja e Manual durante a partida
        public static bool ShowVideoStatus => Current != Difficulty.Hard &&
                                              (GameManager.Instance == null || GameManager.Instance.CurrentMode != GameMode.Maintenance);
    }
}

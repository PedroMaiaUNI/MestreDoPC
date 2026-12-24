using System;

namespace MestreDoPC
{
    // Nome exibido de cada dificuldade: no Contra a IA ela é o rival (GDD 2.1.1).
    public static class DifficultyNames
    {
        public static string Of(GameMode mode, Difficulty difficulty)
        {
            bool ai = mode == GameMode.AIChallenge;
            switch (difficulty)
            {
                case Difficulty.Easy:   return ai ? "IA Amadora" : "Iniciante";
                case Difficulty.Medium: return ai ? "IA Técnica" : "Experiente";
                default:                return ai ? "IA Mestre" : "Mestre";
            }
        }

        // Versão para os recordes, que guardam a dificuldade como texto.
        public static string Of(GameMode mode, string difficulty)
            => Enum.TryParse(difficulty, out Difficulty d) ? Of(mode, d) : difficulty;
    }
}

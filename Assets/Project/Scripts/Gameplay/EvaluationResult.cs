using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    public class EvaluationResult
    {
        public string missionId, missionTitle;
        public GameMode mode;
        public Difficulty difficulty;

        public bool success;                       // missão cumprida: PC liga, atende a todo o pedido do cliente e terminou no prazo
        public bool bootable, timedOut, isNewRecord;
        public int compatibilityScore, requirementsScore, performanceScore, budgetScore, timeScore, penalty;
        public PerformanceEstimator.Estimate performance;   // só quando o PC liga
        public int budget, spent, buildPrice;
        public float elapsedSeconds;

        public string unlockedLevel;               // nível liberado por esta missão, ou null

        public string headline;
        public int outcome;
        public List<string> detailLines = new List<string>();

        public List<string> unmetRequirements = new List<string>();
        public List<string> issues = new List<string>();

        // Missão perdida: nada pontua (o motivo continua nos detalhes).
        public void Fail()
        {
            success = false;
            compatibilityScore = requirementsScore = performanceScore = budgetScore = timeScore = penalty = 0;
        }

        // O PC funciona, mas o cliente não recebeu o que pediu.
        public bool RequestUnmet => bootable && !timedOut && unmetRequirements.Count > 0;

        public int Total => Mathf.Max(0, compatibilityScore + requirementsScore + performanceScore + budgetScore + timeScore - penalty);
    }
}

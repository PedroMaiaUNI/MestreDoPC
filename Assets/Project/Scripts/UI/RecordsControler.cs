using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Mostra os melhores resultados salvos de um modo.
    // Clicar em "Dificuldade" troca o filtro; em "Tempo" ou "Pontos", a ordem.
    public class RecordsController : MonoBehaviour
    {
        [Header("Modo: Montagem, Contra a IA, Manutenção (nesta ordem)")]
        [SerializeField] private Button[] modeButtons = new Button[3];

        [Header("Cabeçalhos clicáveis")]
        [SerializeField] private Button difficultyHeader;
        [SerializeField] private Button timeHeader;
        [SerializeField] private Button pointsHeader;

        [Header("Células: uma linha por recorde, de cima para baixo")]
        [SerializeField] private TMP_Text[] difficultyCells;
        [SerializeField] private TMP_Text[] timeCells;
        [SerializeField] private TMP_Text[] pointsCells;
        [SerializeField] private TMP_Text emptyText;

        private static readonly GameMode[] Modes = { GameMode.Assembly, GameMode.AIChallenge, GameMode.Maintenance };
        private static readonly Color Selected = new Color(0.35f, 0.75f, 1f);

        private GameMode mode = GameMode.Assembly;
        private int difficultyFilter = -1;   // -1 = todas
        private bool sortByTime;

        private void Start()
        {
            for (int i = 0; i < modeButtons.Length && i < Modes.Length; i++)
            {
                var target = Modes[i];
                modeButtons[i].onClick.AddListener(() => { mode = target; difficultyFilter = -1; Refresh(); });
            }
            difficultyHeader.onClick.AddListener(() => { difficultyFilter = difficultyFilter >= 2 ? -1 : difficultyFilter + 1; Refresh(); });
            timeHeader.onClick.AddListener(() => { sortByTime = true; Refresh(); });
            pointsHeader.onClick.AddListener(() => { sortByTime = false; Refresh(); });
            Refresh();
        }

        private void Refresh()
        {
            var records = Query();
            for (int i = 0; i < pointsCells.Length; i++)
            {
                bool used = i < records.Count;
                difficultyCells[i].text = used ? DifficultyNames.Of(mode, records[i].difficulty) : "";
                timeCells[i].text = used ? Fmt(records[i].timeSeconds) : "";
                pointsCells[i].text = used ? records[i].score.ToString() : "";
            }

            emptyText.gameObject.SetActive(records.Count == 0);

            for (int i = 0; i < modeButtons.Length && i < Modes.Length; i++)
                modeButtons[i].image.color = Modes[i] == mode ? Selected : Color.white;

            var difficultyLabel = difficultyHeader.GetComponent<TMP_Text>();
            difficultyLabel.text = difficultyFilter < 0 ? "Dificuldade: todas" : DifficultyNames.Of(mode, (Difficulty)difficultyFilter);
            difficultyLabel.color = difficultyFilter < 0 ? Color.white : Selected;
            timeHeader.GetComponent<TMP_Text>().color = sortByTime ? Selected : Color.white;
            pointsHeader.GetComponent<TMP_Text>().color = sortByTime ? Color.white : Selected;
        }

        private List<RecordEntry> Query()
        {
            if (SaveManager.Instance == null) return new List<RecordEntry>();   // cena aberta fora da Boot
            string modeKey = mode.ToString();
            string difficultyKey = difficultyFilter < 0 ? null : ((Difficulty)difficultyFilter).ToString();
            var found = SaveManager.Instance.Data.records
                .Where(r => r.mode == modeKey && (difficultyKey == null || r.difficulty == difficultyKey));
            found = sortByTime
                ? found.OrderBy(r => r.timeSeconds).ThenByDescending(r => r.score)
                : found.OrderByDescending(r => r.score).ThenBy(r => r.timeSeconds);
            return found.Take(pointsCells.Length).ToList();
        }

        private static string Fmt(float seconds) => $"{(int)seconds / 60:00}:{(int)seconds % 60:00}";

        // Ligar no botão Voltar (OnClick, sem parâmetro).
        public void OnMainMenu()
        {
            if (SceneLoader.Instance != null) SceneLoader.Instance.Load(SceneNames.MainMenu);
            else SceneManager.LoadScene(SceneNames.MainMenu);
        }
    }
}

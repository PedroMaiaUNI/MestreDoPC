using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Seleção de níveis: lista as missões do modo e da dificuldade escolhidos no menu.
    // Missões novas no catálogo aparecem aqui sozinhas.
    public class LevelSelectPanel : MonoBehaviour
    {
        [SerializeField] private MissionCatalogSO missionCatalog;
        [SerializeField] private MaintenanceCatalogSO maintenanceCatalog;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private Transform container;
        [SerializeField] private LevelCard cardTemplate;   // modelo desligado na cena; cada nível é uma cópia

        private readonly List<GameObject> cards = new List<GameObject>();
        private int done;

        // onChosen recebe o id da missão clicada.
        public void Show(GameMode mode, Difficulty difficulty, Action<string> onChosen)
        {
            foreach (var c in cards) Destroy(c);
            cards.Clear();
            done = 0;

            if (mode == GameMode.Maintenance)
                foreach (var c in maintenanceCatalog.All(difficulty))
                    Add(mode, difficulty, c.id, c.title, $"{TimeLabel(c.timeLimitSeconds)}   |   Verba para peças: R$ {c.budget:N0}", onChosen);
            else
                foreach (var m in missionCatalog.All(mode, difficulty))
                    Add(mode, difficulty, m.id, m.title, $"Uso: {ClientWishes.NameOf(m.purpose)}   |   Orçamento: R$ {m.budget:N0}   |   {TimeLabel(m.timeLimitSeconds)}", onChosen);

            titleText.text = $"{ModeName(mode)}: {DifficultyNames.Of(mode, difficulty)}";
            string hint = LevelProgress.Hint(mode);
            progressText.text = $"{done} de {cards.Count} concluídas" + (hint == "" ? "" : "\n" + hint);
            scroll.verticalNormalizedPosition = 1f;
        }

        private void Add(GameMode mode, Difficulty difficulty, string id, string title, string info, Action<string> onChosen)
        {
            bool completed = LevelProgress.IsCompleted(id);
            if (completed) done++;

            var card = Instantiate(cardTemplate, container);
            card.name = "Level_" + id;
            card.gameObject.SetActive(true);
            cards.Add(card.gameObject);
            card.Setup(cards.Count, title, info, completed, LevelProgress.BestScore(mode, difficulty, id), () => onChosen(id));
        }

        private static string ModeName(GameMode mode) => mode switch
        {
            GameMode.AIChallenge => "Contra a IA",
            GameMode.Maintenance => "Manutenção",
            _                    => "Montagem"
        };

        private static string TimeLabel(float seconds)
            => seconds > 0f ? $"Tempo: {(int)seconds / 60:00}:{(int)seconds % 60:00}" : "Sem limite de tempo";
    }
}

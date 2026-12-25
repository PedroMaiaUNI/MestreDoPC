using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Uma linha da seleção de níveis.
    public class LevelCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text numberText;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text infoText;
        [SerializeField] private TMP_Text statusText;

        private static readonly Color DoneColor = new Color(0.47f, 0.90f, 0.55f);
        private static readonly Color PendingColor = new Color(0.72f, 0.75f, 0.80f);

        // bestScore negativo = ainda sem nota.
        public void Setup(int number, string title, string info, bool completed, int bestScore, Action onClick)
        {
            numberText.text = number.ToString();
            titleText.text = title;
            infoText.text = info;
            statusText.text = (completed ? "Concluída" : "Não concluída") + (bestScore >= 0 ? $"\nMelhor nota: {bestScore}" : "");
            statusText.color = completed ? DoneColor : PendingColor;
            button.onClick.AddListener(() => onClick());
        }
    }
}

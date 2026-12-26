using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Páginas em tela cheia com Voltar, Avançar e Pular. Usado na história e na introdução das peças.
    public class SlidesPanel : MonoBehaviour
    {
        private const float MaxImageScale = 1.6f;   // ícones pequenos não são esticados até borrar

        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_Text pageText;
        [SerializeField] private Image image;
        [SerializeField] private Vector2 imageArea = new Vector2(860f, 484f);
        [SerializeField] private GameObject backButton;
        [SerializeField] private GameObject skipButton;
        [SerializeField] private TMP_Text nextLabel;

        private IReadOnlyList<Slide> slides;
        private Action onDone;
        private string lastLabel;
        private int index;

        // done é chamado ao terminar ou pular; lastButton é o texto do botão na última página.
        public void Show(IReadOnlyList<Slide> pages, string lastButton, Action done = null)
        {
            if (pages == null || pages.Count == 0) { done?.Invoke(); return; }
            slides = pages;
            lastLabel = lastButton;
            onDone = done;
            index = 0;
            gameObject.SetActive(true);
            Refresh();
        }

        // Ligar nos botões (OnClick, sem parâmetro).
        public void OnNext()
        {
            if (index >= slides.Count - 1) { OnSkip(); return; }
            index++;
            Refresh();
        }

        public void OnBack()
        {
            if (index == 0) return;
            index--;
            Refresh();
        }

        public void OnSkip()
        {
            gameObject.SetActive(false);
            var done = onDone;
            onDone = null;
            done?.Invoke();
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;   // pausado
            if (Input.GetKeyDown(KeyCode.RightArrow)) OnNext();
            else if (Input.GetKeyDown(KeyCode.LeftArrow)) OnBack();
        }

        private void Refresh()
        {
            var s = slides[index];
            bool last = index == slides.Count - 1;
            titleText.text = s.title;
            bodyText.text = s.text;
            pageText.text = $"{index + 1} de {slides.Count}";
            nextLabel.text = last ? lastLabel : "Avançar";
            backButton.SetActive(index > 0);
            skipButton.SetActive(!last);

            image.gameObject.SetActive(s.image != null);
            if (s.image == null) return;
            image.sprite = s.image;
            Vector2 size = s.image.rect.size;
            image.rectTransform.sizeDelta = size * Mathf.Min(imageArea.x / size.x, imageArea.y / size.y, MaxImageScale);
        }
    }
}

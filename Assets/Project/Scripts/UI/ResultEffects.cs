using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MestreDoPC
{
    // Efeitos da tela de resultado: confete na vitória, borda vermelha e tremor na derrota.
    // Usa tempo não escalado, como o resto da tela.
    public class ResultEffects : MonoBehaviour
    {
        private static readonly Color[] Confetti =
        {
            new Color(0.25f, 0.75f, 1f), new Color(0.47f, 0.90f, 0.55f), new Color(1f, 0.80f, 0.25f),
            new Color(1f, 0.45f, 0.45f), new Color(0.72f, 0.50f, 1f)
        };

        private const int Pieces = 70;
        private const float ConfettiTime = 5f;

        private RectTransform layer;

        public void Play(int outcome, TMP_Text title, TMP_Text record)
        {
            layer = MakeRect("Effects", transform);
            layer.anchorMin = Vector2.zero;
            layer.anchorMax = Vector2.one;
            layer.offsetMin = layer.offsetMax = Vector2.zero;

            StartCoroutine(PopIn(title.rectTransform));
            if (record != null && record.gameObject.activeSelf) StartCoroutine(Pulse(record.rectTransform));
            if (outcome > 0) StartCoroutine(ConfettiRain());
            else if (outcome < 0) StartCoroutine(Defeat(title.rectTransform));
        }

        private static IEnumerator PopIn(RectTransform target)
        {
            const float duration = 0.45f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                // Passa um pouco do tamanho final e volta.
                float k = t / duration - 1f;
                target.localScale = Vector3.one * (1f + 2.7f * k * k * k + 1.7f * k * k);
                yield return null;
            }
            target.localScale = Vector3.one;
        }

        private static IEnumerator Pulse(RectTransform target)
        {
            while (true)
            {
                target.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(Time.unscaledTime * 5f));
                yield return null;
            }
        }

        private IEnumerator ConfettiRain()
        {
            Vector2 half = layer.rect.size * 0.5f;
            var pieces = new RectTransform[Pieces];
            var speed = new Vector3[Pieces];   // x: balanço, y: queda, z: giro

            for (int i = 0; i < Pieces; i++)
            {
                var rect = MakeRect("Confetti", layer);
                rect.sizeDelta = new Vector2(Random.Range(10f, 18f), Random.Range(16f, 28f));
                rect.anchoredPosition = new Vector2(Random.Range(-half.x, half.x), half.y + Random.Range(20f, 900f));
                var image = rect.gameObject.AddComponent<Image>();
                image.color = Confetti[i % Confetti.Length];
                image.raycastTarget = false;
                pieces[i] = rect;
                speed[i] = new Vector3(Random.Range(20f, 70f), Random.Range(320f, 560f), Random.Range(-260f, 260f));
            }

            for (float t = 0f; t < ConfettiTime; t += Time.unscaledDeltaTime)
            {
                float dt = Time.unscaledDeltaTime;
                for (int i = 0; i < Pieces; i++)
                {
                    pieces[i].anchoredPosition += new Vector2(Mathf.Sin(t * 3f + i) * speed[i].x, -speed[i].y) * dt;
                    pieces[i].Rotate(0f, 0f, speed[i].z * dt);
                    // Virando de lado, como papel caindo.
                    pieces[i].localScale = new Vector3(Mathf.Cos(t * 5f + i * 1.7f), 1f, 1f);
                }
                yield return null;
            }
            foreach (var p in pieces) Destroy(p.gameObject);
        }

        private IEnumerator Defeat(RectTransform title)
        {
            var edges = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                bool horizontal = i < 2;
                bool first = i % 2 == 0;
                var rect = MakeRect("Edge", layer);
                rect.anchorMin = new Vector2(!horizontal && !first ? 1f : 0f, horizontal && !first ? 1f : 0f);
                rect.anchorMax = new Vector2(!horizontal && first ? 0f : 1f, horizontal && first ? 0f : 1f);
                rect.pivot = new Vector2(horizontal ? 0.5f : first ? 0f : 1f, horizontal ? (first ? 0f : 1f) : 0.5f);
                rect.sizeDelta = horizontal ? new Vector2(0f, 26f) : new Vector2(26f, 0f);
                rect.anchoredPosition = Vector2.zero;
                edges[i] = rect.gameObject.AddComponent<Image>();
                edges[i].raycastTarget = false;
            }

            const float duration = 1.6f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float left = 1f - t / duration;
                float alpha = left * (0.45f + 0.35f * Mathf.Sin(t * 12f));
                foreach (var e in edges) e.color = new Color(0.95f, 0.20f, 0.20f, alpha);
                title.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 38f) * 2.5f * Mathf.Clamp01(1f - t / 0.6f));
                yield return null;
            }
            title.localRotation = Quaternion.identity;
            foreach (var e in edges) Destroy(e.gameObject);
        }

        private static RectTransform MakeRect(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }
    }
}

using UnityEngine;

namespace MestreDoPC
{
    // Animações da peça. Mexe só no filho Body: a raiz já está no lugar final, então encaixe e regras não esperam a animação.
    public class PartMotion : MonoBehaviour
    {
        private const float ShakeTime = 0.4f, PopTime = 0.18f;

        private Transform body;
        private Vector3 offset;      // de onde a peça vem, em relação à raiz
        private float glide, glideDuration, pop, shake;
        private bool popOnArrive, held;

        public void Init(Transform target)
        {
            body = target;
            enabled = false;
        }

        // Desliza da posição anterior (mundo) até a raiz.
        public void GlideFrom(Vector3 worldPosition, float duration, bool popAtEnd = false)
        {
            offset = transform.InverseTransformPoint(worldPosition);
            glide = glideDuration = duration;
            popOnArrive = popAtEnd;
            enabled = true;
            Apply();
        }

        // Onde a peça aparece agora, mesmo no meio de uma animação.
        public Vector3 VisiblePosition => body.position;

        public void SetHeld(bool value)
        {
            held = value;
            enabled = true;
        }

        public void Shake()
        {
            shake = ShakeTime;
            enabled = true;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (glide > 0f)
            {
                glide -= dt;
                if (glide <= 0f && popOnArrive) pop = PopTime;
            }
            else
            {
                pop = Mathf.Max(0f, pop - dt);
                shake = Mathf.Max(0f, shake - dt);
            }
            Apply();
            if (glide <= 0f && pop <= 0f && shake <= 0f) enabled = false;
        }

        private void Apply()
        {
            float left = glideDuration > 0f ? Mathf.Clamp01(glide / glideDuration) : 0f;
            Vector3 p = offset * (left * left);
            if (shake > 0f) p.x += Mathf.Sin(shake * 55f) * 0.035f * (shake / ShakeTime);
            body.localPosition = p;

            // Ao encaixar, a peça "assenta": achata um pouco e volta.
            float squash = Mathf.Sin(pop / PopTime * Mathf.PI) * 0.14f;
            float size = held ? 1.08f : 1f;
            body.localScale = new Vector3(size * (1f + squash * 0.4f), size * (1f - squash), size * (1f + squash * 0.4f));
        }
    }
}

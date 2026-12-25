using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    // PC ligando (ventoinhas giram e LEDs acendem) ou falhando (LEDs piscam em vermelho e saem faíscas).
    // Ao terminar chama "done", que normalmente abre a tela de resultado.
    public class PowerSequence : MonoBehaviour
    {
        private const float SuccessTime = 1.9f, FailTime = 1.3f, FanSpeed = 900f;
        private static readonly Color OnColor = new Color(0.15f, 0.75f, 1f);
        private static readonly Color FailColor = new Color(1f, 0.12f, 0.08f);
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        private static PowerSequence current;
        public static bool Playing => current != null;

        private struct Fan { public Transform transform; public Vector3 center; public Vector3 axis; }

        private readonly List<Fan> fans = new List<Fan>();
        private readonly List<Material> lights = new List<Material>();

        public static void Play(bool success, Action done = null)
        {
            if (current != null)
            {
                current.SetLights(Color.black);
                Destroy(current.gameObject);
                current = null;
            }

            // Sem nenhuma peça na bancada não há o que animar.
            bool any = false;
            foreach (var s in PartSlot.All) any |= s.Installed != null;
            if (!any) { done?.Invoke(); return; }

            current = new GameObject("PowerSequence").AddComponent<PowerSequence>();
            current.StartCoroutine(current.Run(success, done));
        }

        private void OnDestroy()
        {
            if (current == this) current = null;
        }

        private IEnumerator Run(bool success, Action done)
        {
            Collect();
            if (!success) StartCoroutine(Sparks());

            float duration = success ? SuccessTime : FailTime;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                if (success)
                {
                    SetLights(OnColor * Mathf.Clamp01(t / 0.6f));
                    Spin(FanSpeed * Mathf.Clamp01(t / 0.9f));
                }
                else
                {
                    // Tenta ligar três vezes e apaga.
                    bool blink = t < 0.9f && Mathf.Repeat(t, 0.3f) < 0.14f;
                    SetLights(blink ? FailColor : Color.black);
                    Spin(blink ? 120f : 0f);
                }
                yield return null;
            }

            if (done != null) done();   // as luzes ficam acesas até a cena trocar
            else SetLights(Color.black);
            Destroy(gameObject);
        }

        private void Collect()
        {
            foreach (var slot in PartSlot.All)
            {
                if (slot.Installed == null) continue;
                foreach (var r in slot.Installed.GetComponentsInChildren<MeshRenderer>())
                {
                    foreach (var m in r.materials) if (m.name.StartsWith("PM_Glow")) lights.Add(m);
                    if (!r.name.StartsWith("Fan")) continue;

                    var filter = r.GetComponent<MeshFilter>();
                    if (filter == null || filter.sharedMesh == null) continue;
                    fans.Add(new Fan
                    {
                        transform = r.transform,
                        center = r.transform.TransformPoint(filter.sharedMesh.bounds.center),
                        axis = slot.Installed.transform.up
                    });
                }
            }
        }

        private void Spin(float degreesPerSecond)
        {
            foreach (var f in fans)
                if (f.transform != null) f.transform.RotateAround(f.center, f.axis, degreesPerSecond * Time.deltaTime);
        }

        private void SetLights(Color color)
        {
            foreach (var m in lights) if (m != null) m.SetColor(EmissionColor, color);
        }

        private IEnumerator Sparks()
        {
            Vector3 origin = SparkOrigin();
            var library = PartModelLibrarySO.Instance;
            const int count = 16;
            var sparks = new Transform[count];
            var speeds = new Vector3[count];

            for (int i = 0; i < count; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(go.GetComponent<Collider>());
                if (library != null && library.sparkMaterial != null) go.GetComponent<Renderer>().sharedMaterial = library.sparkMaterial;
                go.transform.SetParent(transform, false);
                go.transform.position = origin;
                go.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.015f, 0.035f);
                sparks[i] = go.transform;
                Vector2 side = UnityEngine.Random.insideUnitCircle * 1.6f;
                speeds[i] = new Vector3(side.x, UnityEngine.Random.Range(1.2f, 2.8f), side.y);
            }

            const float life = 0.8f;
            for (float t = 0f; t < life; t += Time.deltaTime)
            {
                for (int i = 0; i < count; i++)
                {
                    speeds[i] += Vector3.down * (6f * Time.deltaTime);
                    sparks[i].position += speeds[i] * Time.deltaTime;
                    sparks[i].localScale *= 1f - 1.5f * Time.deltaTime;
                }
                yield return null;
            }
            foreach (var s in sparks) Destroy(s.gameObject);
        }

        // As faíscas saem da fonte; sem ela, da primeira peça instalada.
        private static Vector3 SparkOrigin()
        {
            Vector3 origin = Vector3.zero;
            bool found = false;
            foreach (var s in PartSlot.All)
            {
                if (s.Installed == null) continue;
                if (s.category == ComponentCategory.Psu) return s.Installed.transform.position + Vector3.up * 0.18f;
                if (!found) origin = s.Installed.transform.position + Vector3.up * 0.1f;
                found = true;
            }
            return origin;
        }
    }
}

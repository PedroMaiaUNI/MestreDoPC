using UnityEngine;
using UnityEngine.EventSystems;

namespace MestreDoPC
{
    public class DragController : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private float liftHeight = 0.6f;     // altura da peça enquanto é arrastada
        [SerializeField] private float snapDistance = 0.45f;  // raio de encaixe (plano XZ)

        private PartView dragged;
        private Plane dragPlane;
        private Vector3 grabOffset;
        private bool lifted;

        private void Awake()
        {
            if (cam == null) cam = Camera.main;
            dragPlane = new Plane(Vector3.up, new Vector3(0f, liftHeight, 0f));
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;   // pausado
            if (PowerSequence.Playing)          // PC ligando: ninguém mexe nas peças
            {
                if (dragged != null) Cancel();
                return;
            }
            if (dragged == null)
            {
                if (Input.GetMouseButtonDown(0)) TryPick();
            }
            else if (Input.GetMouseButton(0)) Drag();
            else Drop();   // soltou (inclusive se soltou durante a pausa)
        }

        private void TryPick()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return; // clique foi na UI

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 100f)) return;

            var part = hit.collider.GetComponentInParent<PartView>();
            if (part == null) return;

            if (part.CurrentSlot != null && !BuildManager.Instance.CanRemove(part))
            {
                Say("Tire as outras peças antes de remover o gabinete.");
                return;
            }

            AudioManager.Play(part.CurrentSlot != null ? Sfx.Remove : Sfx.Pick);
            if (part.CurrentSlot != null) BuildManager.Instance.Remove(part);

            dragged = part;
            part.Motion.SetHeld(true);
            if (SellZone.Instance != null) SellZone.Instance.BeginDrag(part);
            grabOffset = Vector3.zero;
            lifted = false;
            if (dragPlane.Raycast(ray, out float e))
            {
                grabOffset = part.transform.position - ray.GetPoint(e); // evita a peça "pular" para o cursor
                grabOffset.y = 0f;
            }

            if (!WorkshopFlow.CanAssemble) return;   // na loja a peça só pode ser devolvida
            foreach (var s in PartSlot.All)
                s.SetHighlight(s.category == part.Data.Category, part);
        }

        private void Drag()
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (!dragPlane.Raycast(ray, out float enter)) return;

            Vector3 p = ray.GetPoint(enter) + grabOffset;
            p.y = liftHeight;
            if (!lifted)
            {
                // Sobe suave da bancada até a altura de arrasto.
                Vector3 from = dragged.Motion.VisiblePosition;
                dragged.transform.position = p;
                dragged.Motion.GlideFrom(from, 0.12f);
                lifted = true;
            }
            dragged.transform.position = p;
        }

        private void Cancel()
        {
            foreach (var s in PartSlot.All) s.SetHighlight(false);
            if (SellZone.Instance != null) SellZone.Instance.EndDrag();
            dragged.Motion.SetHeld(false);
            dragged.SendHome();
            dragged = null;
        }

        private void Drop()
        {
            foreach (var s in PartSlot.All) s.SetHighlight(false);
            dragged.Motion.SetHeld(false);

            bool overSell = SellZone.Instance != null && SellZone.Instance.Contains(Input.mousePosition);
            if (SellZone.Instance != null) SellZone.Instance.EndDrag();
            if (overSell)
            {
                if (!SellZone.Instance.TrySell(dragged)) dragged.SendHome();
                dragged = null;
                return;
            }

            PartSlot target = FindBestSlot(dragged);
            if (target != null && !WorkshopFlow.CanAssemble)
            {
                Say("Termine as compras e vá para a bancada para montar.");
                dragged.SendHome();
                dragged = null;
                return;
            }
            if (target != null && BuildManager.Instance.TryInstall(target, dragged, out string msg))
            {
                Say(msg);
            }
            else
            {
                if (target != null)
                {
                    BuildManager.Instance.CanInstall(target, dragged, out string reason);
                    Say(reason);
                    AudioManager.Play(Sfx.Error);
                }
                else Say("Peça devolvida à bandeja.");

                dragged.SendHome();
            }
            dragged = null;
        }

        private PartSlot FindBestSlot(PartView part)
        {
            PartSlot bestMatch = null, bestAny = null;
            float dMatch = float.MaxValue, dAny = float.MaxValue;
            Vector3 p = part.transform.position;

            foreach (var s in PartSlot.All)
            {
                var sp = s.SnapFor(part).position;
                float d = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(sp.x, sp.z));
                if (d > snapDistance) continue;

                if (s.category == part.Data.Category && s.Installed == null && d < dMatch) { bestMatch = s; dMatch = d; }
                if (d < dAny) { bestAny = s; dAny = d; }
            }
            return bestMatch != null ? bestMatch : bestAny;
        }

        private static void Say(string message)
        {
            if (WorkshopHUD.Instance != null) WorkshopHUD.Instance.ShowMessage(message);
        }
    }
}

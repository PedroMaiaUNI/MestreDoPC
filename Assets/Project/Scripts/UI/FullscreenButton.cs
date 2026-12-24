using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MestreDoPC
{
    // O navegador só aceita tela cheia como resposta direta a uma ação do jogador. Pedir ao APERTAR
    // o botão (e não ao soltar, como no OnClick) faz a troca acontecer no mesmo clique no WebGL.
    public class FullscreenButton : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private TMP_Text label;

        private bool shown;

        private void OnEnable() => Refresh();

        private void Update()
        {
            // O jogador também pode sair da tela cheia com Esc, fora do nosso controle.
            if (shown != Screen.fullScreen) Refresh();
        }

        public void OnPointerDown(PointerEventData eventData) => Screen.fullScreen = !Screen.fullScreen;

        private void Refresh()
        {
            shown = Screen.fullScreen;
            if (label != null) label.text = shown ? "Tela cheia: sim" : "Tela cheia: não";
        }
    }
}

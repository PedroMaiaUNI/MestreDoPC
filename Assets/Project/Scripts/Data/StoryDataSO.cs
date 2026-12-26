using System;
using UnityEngine;

namespace MestreDoPC
{
    // Uma página de história ou de explicação.
    [Serializable]
    public class Slide
    {
        public string title;
        [TextArea(3, 8)] public string text;
        public Sprite image;   // opcional
    }

    // Textos e imagens da história (GDD 3.1). Editar no Inspector do asset, sem mexer no código.
    [CreateAssetMenu(menuName = "MestreDoPC/Story")]
    public class StoryDataSO : ScriptableObject
    {
        [Tooltip("Aparece na primeira vez que o jogador clica em Jogar.")]
        public Slide[] opening = Array.Empty<Slide>();
        [Tooltip("Aparece no menu depois de vencer uma missão no nível Mestre em cada um dos três modos.")]
        public Slide[] ending = Array.Empty<Slide>();
    }
}

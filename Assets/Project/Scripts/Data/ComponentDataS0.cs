using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    public abstract class ComponentDataSO : ScriptableObject
    {
        [Header("Identificação")]
        public string id;
        public string brand;
        public string model;
        public int price; // em reais (inteiro simplifica a soma de orçamento)
        [Tooltip("Desmarque para itens que só vêm junto de outra peça (ex.: o cooler de fábrica de uma CPU).")]
        public bool soldSeparately = true;    

        [Header("Apresentação")]
        [TextArea] public string description; // usada nas explicações do Nível 1 e no Manual
        public Sprite icon;
        public GameObject prefab;

        public abstract ComponentCategory Category { get; }
        public string DisplayName => $"{brand} {model}";
        public virtual string SpecsSummary => string.Empty;

        // Ficha técnica do Manual: pares "rótulo, valor", na ordem em que aparecem.
        public abstract IEnumerable<(string label, string value)> SpecSheet();


        private void OnValidate()
        {
            if (string.IsNullOrEmpty(id)) id = name;
        }
    }
}

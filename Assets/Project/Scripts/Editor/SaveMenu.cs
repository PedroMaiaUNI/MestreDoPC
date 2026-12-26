using System;
using UnityEditor;
using UnityEngine;

namespace MestreDoPC
{
    // Ferramentas de teste do save, no menu Tools > MestreDoPC > Save e nos botões do SaveManager (Inspector).
    // Funcionam com o jogo rodando ou parado. Não entram na versão final do jogo.
    public static class SaveMenu
    {
        private const string Root = "Tools/MestreDoPC/Save/";
        private const string UnlockItem = Root + "Liberar todos os níveis";

        public static bool AllUnlocked => Read().allLevelsUnlocked;
        private static bool InGame => Application.isPlaying && SaveManager.Instance != null;

        [MenuItem(UnlockItem, false, 0)]
        public static void ToggleUnlock()
        {
            Change(d => d.allLevelsUnlocked = !d.allLevelsUnlocked);
            Debug.Log("[Save] " + (AllUnlocked ? "Todos os níveis liberados." : "Bloqueio de níveis de volta ao normal."));
        }

        [MenuItem(UnlockItem, true)]
        private static bool CheckUnlock()
        {
            Menu.SetChecked(UnlockItem, AllUnlocked);
            return true;
        }

        [MenuItem(Root + "Mostrar save no Console", false, 1)]
        public static void Print() => Debug.Log(JsonUtility.ToJson(Read(), true));

        [MenuItem(Root + "Apagar progresso e recordes...", false, 20)]
        public static void ClearProgress()
        {
            if (!EditorUtility.DisplayDialog("Apagar progresso",
                "Apaga missões concluídas, recordes e níveis liberados, e a história volta a aparecer. As opções de som ficam. Não dá para desfazer.", "Apagar", "Cancelar")) return;
            Change(d =>
            {
                d.completedMissionIds.Clear();
                d.records.Clear();
                d.allLevelsUnlocked = false;
                d.storySeen = d.endingSeen = d.partsIntroSeen = false;
            });
            Debug.Log("[Save] Progresso e recordes apagados.");
        }

        private static SaveData Read()
        {
            if (InGame) return SaveManager.Instance.Data;
            string json = PlayerPrefs.GetString(SaveManager.Key, "");
            return (json == "" ? null : JsonUtility.FromJson<SaveData>(json)) ?? new SaveData();
        }

        private static void Change(Action<SaveData> change)
        {
            var data = Read();
            change(data);
            if (InGame) { SaveManager.Instance.Save(); return; }
            PlayerPrefs.SetString(SaveManager.Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
    }

    [CustomEditor(typeof(SaveManager))]
    public class SaveManagerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.LabelField("Ferramentas de teste", EditorStyles.boldLabel);
            if (GUILayout.Button(SaveMenu.AllUnlocked ? "Voltar a bloquear os níveis" : "Liberar todos os níveis")) SaveMenu.ToggleUnlock();
            if (GUILayout.Button("Mostrar save no Console")) SaveMenu.Print();
            if (GUILayout.Button("Apagar progresso e recordes...")) SaveMenu.ClearProgress();
        }
    }
}

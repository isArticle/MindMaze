using UnityEditor;

[CustomEditor(typeof(ModelSlot))]
public class ModelSlotEditor : Editor
{
    public override void OnInspectorGUI() // prefab'ın kendi Inspector'ında model yuvasını çizer; sahnedeki kopyada değiştirmeyi engeller
    {
        ModelSlot slot = (ModelSlot)target;

        if (PrefabUtility.IsPartOfPrefabInstance(slot))
        {
            EditorGUILayout.HelpBox("Bu bir prefab kopyası. Modeli prefab'ın kendisinde ya da Managers/AssetHub'da değiştir.", MessageType.Info);
            return;
        }

        ModelSlotGUI.Draw(slot, "Model");
    }
}

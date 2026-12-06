using UnityEditor;
using UnityEngine;

public static class ModelSlotGUI
{
    private static readonly Color EmptyColor = new Color(1f, 0.85f, 0.3f);

    public static void Draw(ModelSlot slot, string label) // model alanını ve yerleşim ayarlarını çizer; değişince modeli bir sonraki karede yeniden kurar
    {
        SerializedObject serialized = new SerializedObject(slot);
        SerializedProperty model = serialized.FindProperty("model");
        SerializedProperty placement = serialized.FindProperty("autoFit");

        EditorGUI.BeginChangeCheck();
        Color previous = GUI.color;
        GUI.color = model.objectReferenceValue == null ? EmptyColor : previous;
        Object picked = EditorGUILayout.ObjectField(label, model.objectReferenceValue, typeof(GameObject), false);
        GUI.color = previous;

        if (picked != model.objectReferenceValue)
        {
            TryAssign(model, picked as GameObject);
        }

        placement.isExpanded = EditorGUILayout.Foldout(placement.isExpanded, "Yerleşim", true);

        if (placement.isExpanded)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(serialized.FindProperty("autoFit"), new GUIContent("Boyu otomatik sığdır"));
            EditorGUILayout.PropertyField(serialized.FindProperty("scale"), new GUIContent("Boyut çarpanı"));
            EditorGUILayout.PropertyField(serialized.FindProperty("offset"), new GUIContent("Kaydırma"));
            EditorGUILayout.PropertyField(serialized.FindProperty("rotation"), new GUIContent("Dönüş"));
            EditorGUI.indentLevel--;
        }

        if (EditorGUI.EndChangeCheck())
        {
            serialized.ApplyModifiedProperties();
            EditorApplication.delayCall += () => ModelSlotApplier.Apply(slot);
        }
    }

    private static void TryAssign(SerializedProperty model, GameObject picked) // sadece geçerli model dosyalarını kabul eder, geçersizde uyarı verir
    {
        if (ModelSlotApplier.IsValidModel(picked))
        {
            model.objectReferenceValue = picked;
            return;
        }

        Debug.LogWarning($"Model kabul edilmedi: '{picked.name}'. Proje klasöründen bir .fbx ya da model prefab'ı sürükle (sahne objesi ya da oyunun kendi prefabları olmaz).");
    }
}

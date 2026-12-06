using UnityEditor;
using UnityEngine;

public static class WallTorchSetup
{
    private const string PrefabPath = "Assets/Prefabs/WallTorch.prefab";
    private const float BaseRadius = 25f;

    public static void Run() // duvar meşalesine tükenince kapanacak alev ve ışığı bağlar; base'in yakınındakileri sınırsız bırakır
    {
        EditPrefab();

        foreach (WallTorch torch in Object.FindObjectsByType<WallTorch>())
        {
            Vector3 flat = new Vector3(torch.transform.position.x, 0f, torch.transform.position.z);
            SerializedObject serialized = new SerializedObject(torch);
            serialized.FindProperty("unlimited").boolValue = flat.magnitude <= BaseRadius;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void EditPrefab() // prefab'daki alev ve ışık objelerini WallTorch'a bağlar
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(PrefabPath);
        WallTorch torch = contents.GetComponent<WallTorch>();
        Transform flame = FindDeep(contents.transform, "Flame");
        Transform light = FindDeep(contents.transform, "Point Light");

        if (torch != null && flame != null && light != null)
        {
            SerializedObject serialized = new SerializedObject(torch);
            SerializedProperty list = serialized.FindProperty("burningParts");
            list.arraySize = 2;
            list.GetArrayElementAtIndex(0).objectReferenceValue = flame.gameObject;
            list.GetArrayElementAtIndex(1).objectReferenceValue = light.gameObject;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(contents, PrefabPath);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static Transform FindDeep(Transform root, string name) // altındaki bu adlı ilk objeyi bulur
    {
        foreach (Transform each in root.GetComponentsInChildren<Transform>(true))
        {
            if (each.name == name)
            {
                return each;
            }
        }

        return null;
    }
}

using UnityEditor;
using UnityEngine;

public static class MemoryItemSetup
{
    public static readonly string[] Keys = { "Phone", "Drawing", "Gift" };
    private static readonly Color[] Colors = { new Color(0.1f, 0.1f, 0.13f), new Color(0.92f, 0.88f, 0.74f), new Color(0.8f, 0.15f, 0.2f) };
    private static readonly Vector3[] Sizes = { new Vector3(0.1f, 0.03f, 0.2f), new Vector3(0.3f, 0.01f, 0.22f), new Vector3(0.2f, 0.14f, 0.2f) };

    public static Color ColorOf(int index) // eşyanın rengini verir
    {
        return Colors[index];
    }

    public static ItemData[] Run() // plaka odasının üç anı eşyasını (telefon, resim, hediye) yoksa oluşturur
    {
        ItemData[] items = new ItemData[Keys.Length];

        for (int i = 0; i < items.Length; i++)
        {
            items[i] = LoadOrCreate(i);
        }

        AssetDatabase.SaveAssets();
        return items;
    }

    private static ItemData LoadOrCreate(int index) // eşya verisini ve elde/yerde prefab'larını oluşturur
    {
        string key = Keys[index];
        string assetPath = "Assets/ScriptableObjects/Item_" + key + ".asset";
        ItemData data = AssetDatabase.LoadAssetAtPath<ItemData>(assetPath);

        if (data != null)
        {
            return data;
        }

        data = ScriptableObject.CreateInstance<ItemData>();
        AssetDatabase.CreateAsset(data, assetPath);
        Material material = MazeParts.LitMaterial("Assets/Materials/Memory_" + key + ".mat", Colors[index]);
        GameObject held = BuildHeld(key, Sizes[index], material);
        GameObject world = BuildWorld(key, Sizes[index], material, data);

        SerializedObject serialized = new SerializedObject(data);
        serialized.FindProperty("displayName").stringValue = key;
        serialized.FindProperty("heldPrefab").objectReferenceValue = held;
        serialized.FindProperty("worldPrefab").objectReferenceValue = world.GetComponent<WorldItem>();
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(data);
        return data;
    }

    private static GameObject BuildHeld(string key, Vector3 size, Material material) // elde görünen greybox modeli kaydeder
    {
        GameObject root = new GameObject(key + "_Held");
        GameObject mesh = PuzzleParts.Part(PrimitiveType.Cube, "Mesh", root.transform, Vector3.zero, size, material);
        PuzzleParts.RemoveCollider(mesh);
        return SaveAndDestroy(root, "Assets/Prefabs/" + key + "_Held.prefab");
    }

    private static GameObject BuildWorld(string key, Vector3 size, Material material, ItemData data) // yerde duran, alınabilen greybox modeli kaydeder
    {
        GameObject root = new GameObject(key + "_World");
        GameObject mesh = PuzzleParts.Part(PrimitiveType.Cube, "Mesh", root.transform, Vector3.up * size.y / 2f, size, material);
        PuzzleParts.RemoveCollider(mesh);

        BoxCollider body = root.AddComponent<BoxCollider>();
        body.size = new Vector3(size.x, Mathf.Max(size.y, 0.06f), size.z);
        body.center = Vector3.up * body.size.y / 2f;

        WorldItem worldItem = root.AddComponent<WorldItem>();
        SerializedObject serialized = new SerializedObject(worldItem);
        serialized.FindProperty("item").objectReferenceValue = data;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return SaveAndDestroy(root, "Assets/Prefabs/" + key + "_World.prefab");
    }

    private static GameObject SaveAndDestroy(GameObject root, string path) // prefab olarak kaydeder, sahnedeki geçici kopyayı siler
    {
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return saved;
    }
}

using UnityEditor;
using UnityEngine;

public static class SealSetup
{
    private const string HeldBase = "Assets/Prefabs/Seal_Held.prefab";
    private const string WorldBase = "Assets/Prefabs/Seal_World.prefab";
    private const string FirstSealPath = "Assets/ScriptableObjects/Seal.asset";
    private const string FirstMaterialPath = "Assets/Materials/SealMat.mat";

    public static readonly string[] Keys = { "Lamp", "Weight", "Table", "Road" };
    private static readonly string[] Names = { "Lamp Seal", "Weight Seal", "Table Seal", "Road Seal" };
    private static readonly Color[] Colors =
    {
        new Color(0.83f, 0f, 0.73f), new Color(0.3f, 0.55f, 1f), new Color(0.35f, 0.9f, 0.5f), new Color(0.95f, 0.25f, 0.25f)
    };

    public static SealData[] Run() // dört anı mührünü (ışık, ağırlık, sofra, yol) hazırlar: ilki mevcut mühür, diğer üçü renkli kopyalar
    {
        SealData[] seals = new SealData[Keys.Length];
        seals[0] = AssetDatabase.LoadAssetAtPath<SealData>(FirstSealPath);
        Rename(seals[0], Names[0]);

        for (int i = 1; i < seals.Length; i++)
        {
            seals[i] = LoadOrCreate(i);
        }

        AssetDatabase.SaveAssets();
        return seals;
    }

    public static Material MaterialOf(int index) // mührün rengindeki materyali verir
    {
        string path = index == 0 ? FirstMaterialPath : MaterialPath(index);
        return AssetDatabase.LoadAssetAtPath<Material>(path);
    }

    private static string MaterialPath(int index) // kopya mührün materyal yolu
    {
        return "Assets/Materials/SealMat_" + Keys[index] + ".mat";
    }

    private static SealData LoadOrCreate(int index) // mühür verisi yoksa renkli elde ve yerde prefab'larıyla birlikte oluşturur
    {
        string assetPath = "Assets/ScriptableObjects/Seal_" + Keys[index] + ".asset";
        SealData data = AssetDatabase.LoadAssetAtPath<SealData>(assetPath);

        if (data != null)
        {
            return data;
        }

        data = ScriptableObject.CreateInstance<SealData>();
        AssetDatabase.CreateAsset(data, assetPath);
        Material material = MazeParts.LitMaterial(MaterialPath(index), Colors[index]);
        GameObject held = MakeVariant(HeldBase, "Assets/Prefabs/Seal_Held_" + Keys[index] + ".prefab", material, null);
        GameObject world = MakeVariant(WorldBase, "Assets/Prefabs/Seal_World_" + Keys[index] + ".prefab", material, data);

        SerializedObject serialized = new SerializedObject(data);
        serialized.FindProperty("displayName").stringValue = Names[index];
        serialized.FindProperty("heldPrefab").objectReferenceValue = held;
        serialized.FindProperty("worldPrefab").objectReferenceValue = world.GetComponent<WorldItem>();
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(data);
        return data;
    }

    private static GameObject MakeVariant(string basePath, string variantPath, Material material, SealData data) // prefab'ın renkli varyantını kaydeder; yerdeki prefab'sa içindeki eşya verisini de bağlar
    {
        GameObject basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(basePath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);

        foreach (MeshRenderer renderer in instance.GetComponentsInChildren<MeshRenderer>(true))
        {
            renderer.sharedMaterial = material;
        }

        if (data != null)
        {
            SerializedObject serialized = new SerializedObject(instance.GetComponent<WorldItem>());
            serialized.FindProperty("item").objectReferenceValue = data;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, variantPath);
        Object.DestroyImmediate(instance);
        return saved;
    }

    private static void Rename(SealData data, string displayName) // ilk mührün adını anı adına çevirir
    {
        SerializedObject serialized = new SerializedObject(data);
        serialized.FindProperty("displayName").stringValue = displayName;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(data);
    }
}

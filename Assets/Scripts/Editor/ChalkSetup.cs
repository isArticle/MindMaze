using UnityEditor;
using UnityEngine;

public static class ChalkSetup
{
    private const string ItemPath = "Assets/ScriptableObjects/Item_Chalk.asset";
    private const string MarkPrefabPath = "Assets/Prefabs/ChalkMark.prefab";
    private static readonly Vector3 Size = new Vector3(0.03f, 0.03f, 0.1f);

    public static void Run() // tebeşir eşyasını, duvar izi prefab'ını, iz havuzunu ve oyuncunun çizim bileşenini kurar; base'e bir tebeşir koyar
    {
        ItemData chalk = LoadOrCreateItem();
        ChalkMark markPrefab = LoadOrCreateMarkPrefab();
        BuildMarks(markPrefab);
        BuildUse(chalk);
        PlaceStartChalk(chalk);
    }

    private static ItemData LoadOrCreateItem() // tebeşir verisini (8 kullanım) ve elde/yerde prefab'larını oluşturur
    {
        ItemData data = AssetDatabase.LoadAssetAtPath<ItemData>(ItemPath);

        if (data != null)
        {
            return data;
        }

        data = ScriptableObject.CreateInstance<ItemData>();
        AssetDatabase.CreateAsset(data, ItemPath);
        Material material = MazeParts.LitMaterial("Assets/Materials/Item_Chalk.mat", new Color(0.93f, 0.93f, 0.88f));
        GameObject held = BuildHeld(material);
        GameObject world = BuildWorld(material, data);

        SerializedObject serialized = new SerializedObject(data);
        serialized.FindProperty("displayName").stringValue = "Chalk";
        serialized.FindProperty("heldPrefab").objectReferenceValue = held;
        serialized.FindProperty("worldPrefab").objectReferenceValue = world.GetComponent<WorldItem>();
        serialized.FindProperty("maxDurability").floatValue = 8f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
        return data;
    }

    private static GameObject BuildHeld(Material material) // elde görünen tebeşir parçasını kaydeder
    {
        GameObject root = new GameObject("Chalk_Held");
        GameObject mesh = PuzzleParts.Part(PrimitiveType.Cube, "Mesh", root.transform, Vector3.zero, Size, material);
        PuzzleParts.RemoveCollider(mesh);
        return SaveAndDestroy(root, "Assets/Prefabs/Chalk_Held.prefab");
    }

    private static GameObject BuildWorld(Material material, ItemData data) // yerde duran, alınabilen tebeşir parçasını kaydeder
    {
        GameObject root = new GameObject("Chalk_World");
        GameObject mesh = PuzzleParts.Part(PrimitiveType.Cube, "Mesh", root.transform, Vector3.up * Size.y / 2f, Size, material);
        PuzzleParts.RemoveCollider(mesh);

        BoxCollider body = root.AddComponent<BoxCollider>();
        body.size = new Vector3(0.1f, 0.06f, 0.14f);
        body.center = Vector3.up * 0.03f;

        WorldItem item = root.AddComponent<WorldItem>();
        SerializedObject serialized = new SerializedObject(item);
        serialized.FindProperty("item").objectReferenceValue = data;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return SaveAndDestroy(root, "Assets/Prefabs/Chalk_World.prefab");
    }

    private static ChalkMark LoadOrCreateMarkPrefab() // duvara yapışan tebeşir izi prefab'ını oluşturur
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(MarkPrefabPath);

        if (existing != null)
        {
            return existing.GetComponent<ChalkMark>();
        }

        GameObject root = new GameObject("ChalkMark");
        SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
        ChalkMark mark = root.AddComponent<ChalkMark>();
        SerializedObject serialized = new SerializedObject(mark);
        serialized.FindProperty("sprite").objectReferenceValue = renderer;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return SaveAndDestroy(root, MarkPrefabPath).GetComponent<ChalkMark>();
    }

    private static void BuildMarks(ChalkMark markPrefab) // Managers altına iz havuzunu kurar
    {
        if (Object.FindAnyObjectByType<ChalkMarks>() != null)
        {
            return;
        }

        GameObject managers = GameObject.Find("Managers");
        GameObject holder = new GameObject("ChalkMarks");
        Undo.RegisterCreatedObjectUndo(holder, "ChalkMarks");

        if (managers != null)
        {
            holder.transform.SetParent(managers.transform, false);
        }

        ChalkMarks marks = holder.AddComponent<ChalkMarks>();
        SerializedObject serialized = new SerializedObject(marks);
        serialized.FindProperty("markPrefab").objectReferenceValue = markPrefab;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildUse(ItemData chalk) // oyuncuya tıkla duvara çizen bileşeni ekler, tuşları hap bileşeninden alır
    {
        PlayerInteractor interactor = Object.FindAnyObjectByType<PlayerInteractor>();
        PillUse pill = Object.FindAnyObjectByType<PillUse>();

        if (interactor == null || pill == null || interactor.GetComponent<ChalkUse>() != null)
        {
            return;
        }

        ChalkUse use = Undo.AddComponent<ChalkUse>(interactor.gameObject);
        SerializedObject serialized = new SerializedObject(use);
        SerializedObject source = new SerializedObject(pill);
        SerializedObject interactorSource = new SerializedObject(interactor);
        serialized.FindProperty("hands").objectReferenceValue = interactor.GetComponent<Hands>();
        serialized.FindProperty("chalkItem").objectReferenceValue = chalk;
        serialized.FindProperty("leftHandAction").objectReferenceValue = source.FindProperty("leftHandAction").objectReferenceValue;
        serialized.FindProperty("rightHandAction").objectReferenceValue = source.FindProperty("rightHandAction").objectReferenceValue;
        serialized.FindProperty("cameraTransform").objectReferenceValue = interactorSource.FindProperty("cameraTransform").objectReferenceValue;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void PlaceStartChalk(ItemData chalk) // başlangıç notunun yanına bir tebeşir koyar (yoksa)
    {
        GameObject items = GameObject.Find("Items");
        BaseLight campfire = Object.FindAnyObjectByType<BaseLight>();

        if (items == null || campfire == null || items.transform.Find("Chalk") != null)
        {
            return;
        }

        Transform group = PuzzleParts.Group(items.transform, "Chalk");
        GameObject piece = (GameObject)PrefabUtility.InstantiatePrefab(chalk.WorldPrefab.gameObject, group);
        piece.name = "Chalk_Start";
        piece.transform.position = campfire.transform.position + new Vector3(-3f, 0.05f, 1.7f);
    }

    private static GameObject SaveAndDestroy(GameObject root, string path) // prefab olarak kaydeder, sahnedeki geçici kopyayı siler
    {
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return saved;
    }
}

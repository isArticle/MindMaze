using TMPro;
using UnityEditor;
using UnityEngine;

public static class PuzzleParts
{
    private const string MaterialFolder = "Assets/Materials/";

    public static Material Stone() // oda eşyaları için koyu taş materyali
    {
        return MazeParts.LitMaterial(MaterialFolder + "Puzzle_Stone.mat", new Color(0.22f, 0.21f, 0.2f));
    }

    public static Material Glow(string name, Color color) // ışıklı parçalar için ışıktan etkilenmeyen düz renkli materyal
    {
        string path = MaterialFolder + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(material, path);
        }

        return material;
    }

    public static GameObject Part(PrimitiveType type, string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material) // verilen şekilde, konumda ve boyutta greybox parça oluşturur
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        return part;
    }

    public static void RemoveCollider(GameObject part) // süs parçasının collider'ını siler
    {
        Object.DestroyImmediate(part.GetComponent<Collider>());
    }

    public static Transform Group(Transform parent, string name) // altında bu adlı grup yoksa oluşturur, varsa onu verir
    {
        Transform existing = parent.Find(name);

        if (existing != null)
        {
            return existing;
        }

        GameObject created = new GameObject(name);
        created.transform.SetParent(parent, false);
        return created.transform;
    }

    public static TextMeshPro Label(Transform parent, Vector3 worldPosition, string text, float size, Vector3 readFrom) // yazıyı okuyan kişinin geleceği yöne bakacak şekilde dünyada duran yazı koyar
    {
        GameObject holder = new GameObject("Label_" + text);
        holder.transform.SetParent(parent, false);
        holder.transform.position = worldPosition;
        holder.transform.rotation = Quaternion.LookRotation(-readFrom, Vector3.up);

        TextMeshPro label = holder.AddComponent<TextMeshPro>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color(0.9f, 0.85f, 0.7f);
        label.rectTransform.sizeDelta = new Vector2(5f, 1f);
        return label;
    }

    public static PuzzleBrazier Brazier(Transform parent, Vector3 position, string label, Vector3 readFrom, ItemData torch) // bulmaca mangalını (taş ayak, çanak, sönük alev ve yazı) kurar
    {
        GameObject root = new GameObject("Brazier_" + label);
        root.transform.SetParent(parent, false);
        root.transform.position = position;

        Material stone = Stone();
        Part(PrimitiveType.Cylinder, "Stand", root.transform, Vector3.up * 0.55f, new Vector3(0.35f, 0.55f, 0.35f), stone);
        Part(PrimitiveType.Cylinder, "Bowl", root.transform, Vector3.up * 1.15f, new Vector3(0.8f, 0.08f, 0.8f), stone);

        GameObject flame = Part(PrimitiveType.Sphere, "Flame", root.transform, Vector3.up * 1.5f, Vector3.one * 0.45f, Glow("Puzzle_Flame", new Color(1f, 0.55f, 0.15f)));
        RemoveCollider(flame);
        Light light = flame.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.6f, 0.25f);
        light.range = 5f;
        light.intensity = 1.5f;
        light.shadows = LightShadows.None;

        Label(root.transform, position + Vector3.up * 2.2f, label, 3f, readFrom);

        PuzzleBrazier brazier = root.AddComponent<PuzzleBrazier>();
        SerializedObject serialized = new SerializedObject(brazier);
        serialized.FindProperty("torchItem").objectReferenceValue = torch;
        serialized.FindProperty("label").stringValue = label;
        serialized.FindProperty("flame").objectReferenceValue = flame;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return brazier;
    }

    public static GameObject NoteStand(Transform parent, Vector3 position, string key) // üstünde not kağıdı duran küçük taş kaide kurar, okunacak metnin anahtarını verir, kaideyi döndürür
    {
        GameObject root = new GameObject("Note_" + key);
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        Part(PrimitiveType.Cube, "Stand", root.transform, Vector3.up * 0.45f, new Vector3(0.6f, 0.9f, 0.6f), Stone());
        Material paper = MazeParts.LitMaterial(MaterialFolder + "Puzzle_Paper.mat", new Color(0.9f, 0.86f, 0.72f));
        Part(PrimitiveType.Cube, "Paper", root.transform, Vector3.up * 0.93f, new Vector3(0.45f, 0.03f, 0.6f), paper);

        Note note = root.AddComponent<Note>();
        SerializedObject serialized = new SerializedObject(note);
        serialized.FindProperty("textKey").stringValue = key;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return root;
    }

    public static void Accent(Transform parent, Vector3 position, Color color) // odayı kendi renginde hafifçe aydınlatan, akıl sağlığını etkilemeyen ışık koyar
    {
        GameObject holder = new GameObject("Accent");
        holder.transform.SetParent(parent, false);
        holder.transform.position = position + Vector3.up * 3f;
        Light light = holder.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = 9f;
        light.intensity = 0.7f;
        light.shadows = LightShadows.None;
    }

    public static void Beacon(Transform parent, Vector3 position) // odanın uzaktan duyulan 3D uğultu kaynağını koyar (sesi kurulum aracı bağlar)
    {
        GameObject holder = new GameObject("Beacon");
        holder.transform.SetParent(parent, false);
        holder.transform.position = position;
        AudioSource source = holder.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = true;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 4f;
        source.maxDistance = 40f;
    }

    public static ItemPlate Plate(Transform parent, Vector3 position, string label, ItemData required, Color itemColor, Vector3 readFrom) // eşya konan taş plakayı (etiketi, yanan halkası ve konan eşya görüntüsüyle) kurar
    {
        GameObject root = new GameObject("Plate_" + label);
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        Part(PrimitiveType.Cube, "Base", root.transform, Vector3.up * 0.05f, new Vector3(1.4f, 0.1f, 1.4f), Stone());

        Material itemMaterial = MazeParts.LitMaterial(MaterialFolder + "Plate_" + label + ".mat", itemColor);
        GameObject placed = Part(PrimitiveType.Cube, "Placed", root.transform, Vector3.up * 0.2f, new Vector3(0.5f, 0.12f, 0.5f), itemMaterial);
        RemoveCollider(placed);
        GameObject glow = Part(PrimitiveType.Cylinder, "Glow", root.transform, Vector3.up * 0.11f, new Vector3(1.6f, 0.01f, 1.6f), Glow("Plate_Glow", new Color(1f, 0.6f, 0.2f)));
        RemoveCollider(glow);
        Label(root.transform, position + Vector3.up * 1.2f, label, 3f, readFrom);

        ItemPlate plate = root.AddComponent<ItemPlate>();
        SerializedObject serialized = new SerializedObject(plate);
        serialized.FindProperty("requiredItem").objectReferenceValue = required;
        serialized.FindProperty("label").stringValue = label;
        serialized.FindProperty("placedVisual").objectReferenceValue = placed;
        serialized.FindProperty("glow").objectReferenceValue = glow;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return plate;
    }

    public static RotatingStone Stone(Transform parent, Vector3 position, string name, int startIndex, Vector3 readFrom) // koltuk üstünde dönen simge taşını (yazısıyla) kurar
    {
        GameObject root = new GameObject("Stone_" + name);
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        Part(PrimitiveType.Cylinder, "Stool", root.transform, Vector3.up * 0.25f, new Vector3(0.7f, 0.25f, 0.7f), Stone());

        GameObject rotor = new GameObject("Rotor");
        rotor.transform.SetParent(root.transform, false);
        rotor.transform.localPosition = Vector3.up * 0.75f;
        Part(PrimitiveType.Cylinder, "Body", rotor.transform, Vector3.zero, new Vector3(0.55f, 0.25f, 0.55f), Stone());
        GameObject marker = Part(PrimitiveType.Cube, "Marker", rotor.transform, new Vector3(0f, 0.1f, 0.22f), new Vector3(0.12f, 0.3f, 0.12f), Glow("Stone_Marker", new Color(1f, 0.7f, 0.3f)));
        RemoveCollider(marker);

        TextMeshPro label = Label(root.transform, position + Vector3.up * 1.6f, "Stone", 3f, readFrom);

        RotatingStone stone = root.AddComponent<RotatingStone>();
        SerializedObject serialized = new SerializedObject(stone);
        serialized.FindProperty("rotor").objectReferenceValue = rotor.transform;
        serialized.FindProperty("label").objectReferenceValue = label;
        serialized.FindProperty("startIndex").intValue = startIndex;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return stone;
    }

    public static SealPedestal Pedestal(Transform parent, Vector3 position, SealData seal, RoomPuzzle puzzle) // mührün durduğu taş kaideyi kurar; bulmaca verilirse mühür çözülene kadar gizli kalır
    {
        GameObject root = new GameObject("SealPedestal_" + seal.DisplayName);
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        Part(PrimitiveType.Cylinder, "Base", root.transform, Vector3.up * 0.4f, new Vector3(1f, 0.4f, 1f), Stone());

        GameObject sealObject = (GameObject)PrefabUtility.InstantiatePrefab(seal.WorldPrefab.gameObject, root.transform);
        sealObject.name = "MemorySeal_" + seal.DisplayName;
        sealObject.transform.position = position + Vector3.up * 1.05f;

        if (puzzle != null)
        {
            SerializedObject anchored = new SerializedObject(puzzle);
            anchored.FindProperty("soundAnchor").objectReferenceValue = root.transform;
            anchored.ApplyModifiedPropertiesWithoutUndo();
        }

        CompassTarget marker = root.AddComponent<CompassTarget>();
        SealPedestal pedestal = root.AddComponent<SealPedestal>();
        SerializedObject serialized = new SerializedObject(pedestal);
        serialized.FindProperty("puzzle").objectReferenceValue = puzzle;
        serialized.FindProperty("sealObject").objectReferenceValue = sealObject;
        serialized.FindProperty("sealData").objectReferenceValue = seal;
        serialized.FindProperty("compassMarker").objectReferenceValue = marker;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return pedestal;
    }
}

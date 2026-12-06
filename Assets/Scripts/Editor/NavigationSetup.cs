using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class NavigationSetup
{
    private const string CompassItemPath = "Assets/ScriptableObjects/Compass.asset";
    private const string CompassHeldPath = "Assets/Prefabs/Compass_Held.prefab";
    private const string CompassWorldPath = "Assets/Prefabs/Compass_World.prefab";
    private const string SealWorldPath = "Assets/Prefabs/Seal_World.prefab";
    private const float BeamHalfHeight = 150f;
    private static readonly Vector3 CompassSpot = new Vector3(0f, 0.05f, 18f);

    public static void Run(Scene scene) // yön bulma adımının asset'lerini ve sahne kurulumunu yapar, tekrar çalışınca var olanı bozmaz
    {
        Material body = GetOrCreateLitMaterial("Assets/Materials/Compass.mat", new Color(0.75f, 0.6f, 0.25f));
        Material needle = GetOrCreateLitMaterial("Assets/Materials/CompassNeedle.mat", new Color(0.85f, 0.1f, 0.1f));

        ItemData compassItem = GetOrCreateCompassItem(body, needle);
        AddTargetToSealPrefab();
        AddTargetsToSockets();
        PlaceCompass(scene, compassItem);
        CreateLightBeam();
        SizeLightBeam();
        AddBeamFader();
    }

    private static ItemData GetOrCreateCompassItem(Material body, Material needle) // pusula eşyasını ve elde/yerde prefab'larını oluşturur
    {
        ItemData item = AssetDatabase.LoadAssetAtPath<ItemData>(CompassItemPath);

        if (item != null)
        {
            return item;
        }

        item = ScriptableObject.CreateInstance<ItemData>();
        AssetDatabase.CreateAsset(item, CompassItemPath);

        GameObject held = BuildCompassModel("Compass_Held", body, needle, out Transform heldNeedle);
        held.transform.localPosition = new Vector3(0f, 0.17f, -0.05f);
        held.transform.localRotation = Quaternion.Euler(-60f, 0f, 0f);
        Compass compass = held.AddComponent<Compass>();
        Assign(compass, "needle", heldNeedle);
        GameObject heldPrefab = SaveAsPrefab(held, CompassHeldPath);

        GameObject world = BuildCompassModel("Compass_World", body, needle, out _);
        BoxCollider collider = world.AddComponent<BoxCollider>();
        collider.size = new Vector3(0.3f, 0.06f, 0.3f);
        WorldItem worldItem = world.AddComponent<WorldItem>();
        Assign(worldItem, "item", item);
        GameObject worldPrefab = SaveAsPrefab(world, CompassWorldPath);

        SerializedObject serialized = new SerializedObject(item);
        serialized.FindProperty("displayName").stringValue = "Compass";
        serialized.FindProperty("heldPrefab").objectReferenceValue = heldPrefab;
        serialized.FindProperty("worldPrefab").objectReferenceValue = worldPrefab.GetComponent<WorldItem>();
        serialized.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        return item;
    }

    private static GameObject BuildCompassModel(string name, Material body, Material needle, out Transform needlePivot) // kök + Visual altında gövde ve iğneden oluşan greybox pusula kurar
    {
        GameObject root = new GameObject(name);
        Transform visual = new GameObject("Visual").transform;
        visual.SetParent(root.transform, false);

        CreatePart(PrimitiveType.Cylinder, "Body", visual, Vector3.zero, new Vector3(0.12f, 0.01f, 0.12f), body);

        needlePivot = new GameObject("Needle").transform;
        needlePivot.SetParent(visual, false);
        needlePivot.localPosition = new Vector3(0f, 0.012f, 0f);
        CreatePart(PrimitiveType.Cube, "Tip", needlePivot, new Vector3(0f, 0f, 0.03f), new Vector3(0.012f, 0.004f, 0.06f), needle);

        return root;
    }

    private static void AddTargetToSealPrefab() // yerdeki mühür prefab'ına pusula hedefi (mühür) ekler
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(SealWorldPath);

        if (contents.GetComponent<CompassTarget>() == null)
        {
            CompassTarget target = contents.AddComponent<CompassTarget>();
            AssignEnum(target, "kind", (int)CompassTargetKind.Seal);
            PrefabUtility.SaveAsPrefabAsset(contents, SealWorldPath);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void AddTargetsToSockets() // sahnedeki mühür yuvalarına pusula hedefi (yuva) ekler
    {
        foreach (SealSocket socket in Object.FindObjectsByType<SealSocket>())
        {
            if (socket.GetComponent<CompassTarget>() == null)
            {
                CompassTarget target = Undo.AddComponent<CompassTarget>(socket.gameObject);
                AssignEnum(target, "kind", (int)CompassTargetKind.Socket);
            }
        }
    }

    private static void PlaceCompass(Scene scene, ItemData compassItem) // base'in kuzey kapısının hemen dışına bir pusula koyar
    {
        foreach (WorldItem existing in Object.FindObjectsByType<WorldItem>())
        {
            if (existing.Item == compassItem)
            {
                return;
            }
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CompassWorldPath);
        GameObject placed = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        placed.transform.position = CompassSpot;
        Undo.RegisterCreatedObjectUndo(placed, "Place Compass");
    }

    private static void CreateLightBeam() // kamp ateşinden göğe uzanan, her yerden görünen ışık sütununu kurar
    {
        BaseLight campfire = Object.FindAnyObjectByType<BaseLight>();

        if (campfire == null || campfire.transform.Find("LightBeam") != null)
        {
            return;
        }

        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = "LightBeam";
        Object.DestroyImmediate(beam.GetComponent<Collider>());
        beam.transform.position = campfire.transform.position + Vector3.up * 60f;
        beam.transform.localScale = new Vector3(0.8f, 60f, 0.8f);
        beam.transform.SetParent(campfire.transform, true);

        MeshRenderer renderer = beam.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = GetOrCreateBeamMaterial();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        NavMeshModifier modifier = beam.AddComponent<NavMeshModifier>();
        modifier.ignoreFromBuild = true;
        Undo.RegisterCreatedObjectUndo(beam, "Light Beam");
    }

    private static void SizeLightBeam() // sütunu 8 m'lik duvarların arasından da görülebilsin diye uzatır
    {
        BaseLight campfire = Object.FindAnyObjectByType<BaseLight>();
        Transform beam = campfire != null ? campfire.transform.Find("LightBeam") : null;

        if (beam == null)
        {
            return;
        }

        Undo.RecordObject(beam, "Light Beam");
        beam.localPosition = Vector3.up * BeamHalfHeight;
        beam.localScale = new Vector3(0.8f, BeamHalfHeight, 0.8f);
    }

    private static void AddBeamFader() // ışık sütununa oyuncu base dışındayken açılıp içindeyken kapanan scripti ekler
    {
        BaseLight campfire = Object.FindAnyObjectByType<BaseLight>();
        Transform beam = campfire != null ? campfire.transform.Find("LightBeam") : null;
        PlayerController player = Object.FindAnyObjectByType<PlayerController>();

        if (beam == null || player == null || beam.GetComponent<LightBeam>() != null)
        {
            return;
        }

        LightBeam fader = Undo.AddComponent<LightBeam>(beam.gameObject);
        Assign(fader, "player", player.transform);
        Assign(fader, "beamRenderer", beam.GetComponent<MeshRenderer>());
    }

    private static Material GetOrCreateBeamMaterial() // ışık sütunu için saydam, eklemeli (parlayan) URP Unlit materyal
    {
        const string path = "Assets/Materials/LightBeam.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material != null)
        {
            return material;
        }

        material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 2f);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.One);
        material.SetFloat("_ZWrite", 0f);
        material.SetOverrideTag("RenderType", "Transparent");
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = (int)RenderQueue.Transparent;
        material.SetColor("_BaseColor", new Color(1f, 0.55f, 0.2f, 0.25f));
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static Material GetOrCreateLitMaterial(string path, Color color) // düz renkli URP Lit materyal; varsa olanı verir
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(material, path);
        }

        return material;
    }

    private static void CreatePart(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material) // collider'sız greybox parça oluşturur
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static GameObject SaveAsPrefab(GameObject temporary, string path) // geçici objeyi prefab olarak kaydedip sahneden siler
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temporary, path);
        Object.DestroyImmediate(temporary);
        return prefab;
    }

    private static void Assign(Object owner, string field, Object value) // private serialized alana referans atar
    {
        SerializedObject serialized = new SerializedObject(owner);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedProperties();
    }

    private static void AssignEnum(Object owner, string field, int value) // private serialized enum alanına değer atar
    {
        SerializedObject serialized = new SerializedObject(owner);
        serialized.FindProperty(field).enumValueIndex = value;
        serialized.ApplyModifiedProperties();
    }
}

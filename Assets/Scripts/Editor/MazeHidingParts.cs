using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public static class MazeHidingParts
{
    private const string PrefabPath = "Assets/Prefabs/HidingCabinet.prefab";
    private const string MaterialPath = "Assets/Materials/Cabinet.mat";
    private const float PanelThickness = 0.06f;
    private const float SlitBottom = 1.6f;
    private const float SlitTop = 1.8f;
    private const float PlayerRootHeight = 1f;
    private const float HideBackShift = 0.15f;
    private const float ExitDistance = 1.1f;
    private static readonly Vector3 Size = new Vector3(1.4f, 2.3f, 1f);

    public static void Build(Transform parent, Vector3 ground, Vector3 towardWall, float halfCell) // dolabı sırtı duvara gelecek, kapısı koridora bakacak şekilde yerleştirir
    {
        GameObject cabinet = (GameObject)PrefabUtility.InstantiatePrefab(GetOrCreatePrefab(), parent);
        cabinet.name = "Hiding";
        cabinet.transform.localPosition = ground + towardWall * (halfCell - Size.z / 2f);
        cabinet.transform.localRotation = Quaternion.LookRotation(-towardWall);
    }

    private static GameObject GetOrCreatePrefab() // dolap prefab'ını verir, yoksa greybox olarak oluşturur
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);

        if (prefab != null)
        {
            return prefab;
        }

        GameObject root = new GameObject("HidingCabinet");
        BuildPanels(root.transform, MazeParts.LitMaterial(MaterialPath, new Color(0.22f, 0.13f, 0.07f)));

        BoxCollider body = root.AddComponent<BoxCollider>();
        body.center = Vector3.up * (Size.y / 2f);
        body.size = Size;
        AddObstacle(root);
        root.AddComponent<NavMeshModifier>().ignoreFromBuild = true;

        Transform hidePoint = AddPoint(root.transform, "HidePoint", new Vector3(0f, PlayerRootHeight, -HideBackShift));
        Transform exitPoint = AddPoint(root.transform, "ExitPoint", new Vector3(0f, PlayerRootHeight, ExitDistance));

        SerializedObject serialized = new SerializedObject(root.AddComponent<HidingSpot>());
        serialized.FindProperty("body").objectReferenceValue = body;
        serialized.FindProperty("hidePoint").objectReferenceValue = hidePoint;
        serialized.FindProperty("exitPoint").objectReferenceValue = exitPoint;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static void BuildPanels(Transform root, Material material) // arka, yanlar, tavan ve ortasında bakma yarığı olan kapıyı ince panellerden kurar
    {
        float side = (Size.x - PanelThickness) / 2f;
        float face = (Size.z - PanelThickness) / 2f;
        float middle = Size.y / 2f;

        MazeParts.Panel("Back", root, new Vector3(0f, middle, -face), new Vector3(Size.x, Size.y, PanelThickness), material);
        MazeParts.Panel("Left", root, new Vector3(-side, middle, 0f), new Vector3(PanelThickness, Size.y, Size.z), material);
        MazeParts.Panel("Right", root, new Vector3(side, middle, 0f), new Vector3(PanelThickness, Size.y, Size.z), material);
        MazeParts.Panel("Top", root, new Vector3(0f, Size.y - PanelThickness / 2f, 0f), new Vector3(Size.x, PanelThickness, Size.z), material);
        MazeParts.Panel("DoorBottom", root, new Vector3(0f, SlitBottom / 2f, face), new Vector3(Size.x, SlitBottom, PanelThickness), material);
        MazeParts.Panel("DoorTop", root, new Vector3(0f, (SlitTop + Size.y) / 2f, face), new Vector3(Size.x, Size.y - SlitTop, PanelThickness), material);
    }

    private static void AddObstacle(GameObject root) // yaratıklar dolabın etrafından dolaşsın diye NavMesh engeli ekler
    {
        NavMeshObstacle obstacle = root.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = Vector3.up * (Size.y / 2f);
        obstacle.size = Size;
        obstacle.carving = true;
    }

    private static Transform AddPoint(Transform root, string name, Vector3 position) // dolaba göre işaret noktası oluşturur
    {
        Transform point = new GameObject(name).transform;
        point.SetParent(root, false);
        point.localPosition = position;
        return point;
    }
}

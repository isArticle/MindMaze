using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public static class MazeGateParts
{
    private const string PanelPath = "Assets/Prefabs/GatePanel.prefab";
    private const string MaterialPath = "Assets/Materials/Gate.mat";
    private const float HiddenMargin = 0.1f;
    private static readonly Vector3 PanelSize = new Vector3(3f, 8f, 1f);

    public static void Build<T>(Transform parent, Vector3 ground, bool passageAlongZ, float width, float height) where T : MazeGate // koridoru kesen, zeminden yükselen kayan duvarı kurar
    {
        GameObject gate = new GameObject("Gate");
        gate.transform.SetParent(parent, false);
        gate.transform.localPosition = ground;
        gate.transform.localRotation = Quaternion.Euler(0f, passageAlongZ ? 0f : 90f, 0f);

        Vector3 size = new Vector3(width, height, PanelSize.z);
        BoxCollider blocker = AddBlocker(gate, size);
        NavMeshObstacle obstacle = AddObstacle(gate, size);
        gate.AddComponent<NavMeshModifier>().ignoreFromBuild = true;

        GameObject panel = (GameObject)PrefabUtility.InstantiatePrefab(GetOrCreatePanel(), gate.transform);
        panel.transform.localScale = new Vector3(width / PanelSize.x, height / PanelSize.y, 1f);

        SerializedObject serialized = new SerializedObject(gate.AddComponent<T>());
        serialized.FindProperty("blocker").objectReferenceValue = blocker;
        serialized.FindProperty("obstacle").objectReferenceValue = obstacle;
        serialized.FindProperty("panel").objectReferenceValue = panel.transform;
        serialized.FindProperty("loweredDepth").floatValue = height + HiddenMargin;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static BoxCollider AddBlocker(GameObject gate, Vector3 size) // oyuncuyu ve görüşü kesen collider'ı kapalı olarak ekler
    {
        BoxCollider blocker = gate.AddComponent<BoxCollider>();
        blocker.center = Vector3.up * (size.y / 2f);
        blocker.size = size;
        blocker.enabled = false;
        return blocker;
    }

    private static NavMeshObstacle AddObstacle(GameObject gate, Vector3 size) // yaratık yolunu kesen, NavMesh'i oyan engeli kapalı olarak ekler
    {
        NavMeshObstacle obstacle = gate.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = Vector3.up * (size.y / 2f);
        obstacle.size = size;
        obstacle.carving = true;
        obstacle.carveOnlyStationary = false;
        obstacle.enabled = false;
        return obstacle;
    }

    private static GameObject GetOrCreatePanel() // kayan duvarın görünüş prefab'ını verir, yoksa greybox olarak oluşturur
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PanelPath);

        if (prefab != null)
        {
            return prefab;
        }

        GameObject root = new GameObject("GatePanel");
        Material material = MazeParts.LitMaterial(MaterialPath, new Color(0.28f, 0.2f, 0.16f));
        MazeParts.Panel("Greybox", root.transform, Vector3.up * (PanelSize.y / 2f), PanelSize, material);

        prefab = PrefabUtility.SaveAsPrefabAsset(root, PanelPath);
        Object.DestroyImmediate(root);
        return prefab;
    }
}

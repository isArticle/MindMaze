using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AssetHubSetup
{
    private const string PrefabFolder = "Assets/Prefabs";
    private static readonly string[] KeepVisibleNames = { "Needle", "LightBeam" };

    public static void Run(Scene scene) // görünüşü olan her prefaba ve sahnedeki kamp ateşi/yuvalara model yuvası ekler, Managers/AssetHub objesini kurar
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
        {
            EnsureSlotInPrefab(AssetDatabase.GUIDToAssetPath(guid));
        }

        BaseLight campfire = Object.FindAnyObjectByType<BaseLight>();

        if (campfire != null)
        {
            EnsureSlotInScene(campfire.gameObject, null);
        }

        foreach (SealSocket socket in Object.FindObjectsByType<SealSocket>())
        {
            GameObject placedVisual = new SerializedObject(socket).FindProperty("placedVisual").objectReferenceValue as GameObject;
            EnsureSlotInScene(socket.gameObject, placedVisual);
        }

        EnsureHub(scene);
    }

    private static void EnsureSlotInPrefab(string path) // prefabda yuva yoksa ve mesh görünüşü varsa yuvayı ekleyip greybox parçalarını kaydeder
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(path);
        List<Renderer> greybox = GreyboxOf(contents, null);

        if (contents.GetComponent<ModelSlot>() == null && greybox.Count > 0)
        {
            AddSlot(contents, greybox);
            PrefabUtility.SaveAsPrefabAsset(contents, path);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void EnsureSlotInScene(GameObject target, GameObject exclude) // sahne objesine (prefab kopyası değilse) yuvayı ekler
    {
        if (target.GetComponent<ModelSlot>() != null || PrefabUtility.IsPartOfPrefabInstance(target))
        {
            return;
        }

        List<Renderer> greybox = GreyboxOf(target, exclude);

        if (greybox.Count > 0)
        {
            Undo.RecordObject(target, "Model yuvası");
            AddSlot(target, greybox);
        }
    }

    private static void AddSlot(GameObject target, List<Renderer> greybox) // yuvayı ekler ve gizlenecek greybox parçalarını yazar
    {
        ModelSlot slot = target.AddComponent<ModelSlot>();
        SerializedObject serialized = new SerializedObject(slot);
        SerializedProperty list = serialized.FindProperty("greyboxRenderers");
        list.arraySize = greybox.Count;

        for (int i = 0; i < greybox.Count; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = greybox[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static List<Renderer> GreyboxOf(GameObject root, GameObject exclude) // mesh renderer'ları toplar; pusula iğnesi, ışık sütunu ve takılı mühür görüntüsü gibi oyunun kullandığı parçaları dışarıda bırakır
    {
        List<Renderer> result = new List<Renderer>();

        foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
        {
            if (!IsKept(renderer.transform, root.transform, exclude))
            {
                result.Add(renderer);
            }
        }

        return result;
    }

    private static bool IsKept(Transform part, Transform root, GameObject exclude) // parça (ya da üstlerinden biri) her zaman görünür kalması gereken bir obje mi
    {
        for (Transform current = part; current != null && current != root.parent; current = current.parent)
        {
            bool named = System.Array.IndexOf(KeepVisibleNames, current.name) >= 0;

            if (named || (exclude != null && current.gameObject == exclude))
            {
                return true;
            }
        }

        return false;
    }

    private static void EnsureHub(Scene scene) // Managers altında AssetHub objesini kurar
    {
        if (Object.FindAnyObjectByType<AssetHub>() != null)
        {
            return;
        }

        GameObject managers = System.Array.Find(scene.GetRootGameObjects(), root => root.name == "Managers");
        GameObject hub = new GameObject("AssetHub");
        Undo.RegisterCreatedObjectUndo(hub, "AssetHub");

        if (managers != null)
        {
            Undo.SetTransformParent(hub.transform, managers.transform, "AssetHub");
        }

        hub.AddComponent<AssetHub>();
    }
}

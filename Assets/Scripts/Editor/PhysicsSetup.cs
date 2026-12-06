using UnityEditor;
using UnityEngine;

public static class PhysicsSetup
{
    private const string PrefabFolder = "Assets/Prefabs";

    public static void Run() // yerdeki her eşya prefab'ına (varyantlar tabandan alır) fırlatılınca fizikle uçmasını sağlayan Rigidbody ekler
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
        {
            AddBody(AssetDatabase.GUIDToAssetPath(guid));
        }
    }

    private static void AddBody(string path) // eşya prefab'ına kinematik Rigidbody ekleyip eşyaya bağlar
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(path);
        WorldItem item = contents.GetComponent<WorldItem>();

        if (item != null && !PrefabUtility.IsPartOfVariantPrefab(contents))
        {
            Rigidbody body = contents.GetComponent<Rigidbody>() != null ? contents.GetComponent<Rigidbody>() : contents.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.mass = 0.5f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.linearDamping = 3f;
            body.angularDamping = 8f;

            SerializedObject serialized = new SerializedObject(item);
            serialized.FindProperty("physicsBody").objectReferenceValue = body;
            serialized.FindProperty("restSpeed").floatValue = 0.25f;
            serialized.FindProperty("maxFlightTime").floatValue = 2.5f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(contents, path);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }
}

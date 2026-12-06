using UnityEditor;
using UnityEngine;

public static class CreatureGaitSetup
{
    private const string CreaturePrefabPath = "Assets/Prefabs/Creature.prefab";
    private const string CapsuleName = "Capsule";

    public static void Run() // yaratık prefab'ına yürüme/koşma görüntüsünü ekler, kapsül görünüşünü eğilebilsin diye alt objeye taşır
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(CreaturePrefabPath);
        MoveCapsuleToChild(contents);

        CreatureGait gait = contents.GetComponent<CreatureGait>();

        if (gait == null)
        {
            gait = contents.AddComponent<CreatureGait>();
        }

        Assign(gait, "agent", contents.GetComponent<UnityEngine.AI.NavMeshAgent>());
        Assign(contents.GetComponent<CreatureAudio>(), "gait", gait);

        PrefabUtility.SaveAsPrefabAsset(contents, CreaturePrefabPath);
        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void MoveCapsuleToChild(GameObject root) // kökteki mesh'i "Capsule" alt objesine taşır, model yuvasındaki greybox kaydını günceller
    {
        MeshFilter oldFilter = root.GetComponent<MeshFilter>();
        MeshRenderer oldRenderer = root.GetComponent<MeshRenderer>();

        if (oldFilter == null || oldRenderer == null)
        {
            return;
        }

        GameObject capsule = new GameObject(CapsuleName);
        capsule.layer = root.layer;
        capsule.transform.SetParent(root.transform, false);
        EditorUtility.CopySerialized(oldFilter, capsule.AddComponent<MeshFilter>());
        MeshRenderer newRenderer = capsule.AddComponent<MeshRenderer>();
        EditorUtility.CopySerialized(oldRenderer, newRenderer);

        ReplaceGreybox(root.GetComponent<ModelSlot>(), oldRenderer, newRenderer);
        Object.DestroyImmediate(oldRenderer);
        Object.DestroyImmediate(oldFilter);
    }

    private static void ReplaceGreybox(ModelSlot slot, Renderer oldRenderer, Renderer newRenderer) // yuvanın greybox listesinde eski renderer yerine yenisini yazar
    {
        if (slot == null)
        {
            return;
        }

        SerializedObject serialized = new SerializedObject(slot);
        SerializedProperty list = serialized.FindProperty("greyboxRenderers");

        for (int i = 0; i < list.arraySize; i++)
        {
            SerializedProperty element = list.GetArrayElementAtIndex(i);

            if (element.objectReferenceValue == oldRenderer)
            {
                element.objectReferenceValue = newRenderer;
            }
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Assign(Object owner, string field, Object value) // private serialized alana referans atar
    {
        SerializedObject serialized = new SerializedObject(owner);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

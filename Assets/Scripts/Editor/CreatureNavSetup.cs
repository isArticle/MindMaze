using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class CreatureNavSetup
{
    private const int BaseArea = 3;
    private const string BaseAreaName = "Base";
    private const string CreaturePrefabPath = "Assets/Prefabs/Creature.prefab";
    private static readonly Vector3 BaseVolumeSize = new Vector3(27f, 6f, 27f);

    public static void Run(Scene scene) // base'i yaratıkların giremediği ayrı bir NavMesh alanı yapar
    {
        NameBaseArea();
        CreateBaseVolume(scene);
        ExcludeBaseFromCreature();
    }

    private static void NameBaseArea() // Navigation alanlarında 3 numaralı alanın adını "Base" yapar
    {
        Object settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0];
        SerializedObject serialized = new SerializedObject(settings);
        SerializedProperty name = serialized.FindProperty("areas").GetArrayElementAtIndex(BaseArea).FindPropertyRelative("name");

        if (name.stringValue != BaseAreaName)
        {
            name.stringValue = BaseAreaName;
            serialized.ApplyModifiedProperties();
        }
    }

    private static void CreateBaseVolume(Scene scene) // base'in içini kaplayan hacmi "Base" alanı olarak işaretler
    {
        Transform environment = FindRoot(scene, "Environment");
        Transform maze = environment != null ? environment.Find("Maze") : null;

        if (maze == null || environment.Find("BaseNavArea") != null)
        {
            return;
        }

        GameObject area = new GameObject("BaseNavArea");
        Undo.RegisterCreatedObjectUndo(area, "Base Nav Area");
        area.transform.SetParent(environment, false);
        area.transform.position = maze.position;

        NavMeshModifierVolume volume = area.AddComponent<NavMeshModifierVolume>();
        volume.size = BaseVolumeSize;
        volume.center = Vector3.up * (BaseVolumeSize.y / 2f);
        volume.area = BaseArea;
    }

    private static void ExcludeBaseFromCreature() // yaratık prefab'ının NavMeshAgent'ı Base alanında yol çizemez
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(CreaturePrefabPath);
        NavMeshAgent agent = contents.GetComponent<NavMeshAgent>();
        int mask = NavMesh.AllAreas & ~(1 << BaseArea);

        if (agent != null && agent.areaMask != mask)
        {
            agent.areaMask = mask;
            PrefabUtility.SaveAsPrefabAsset(contents, CreaturePrefabPath);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static Transform FindRoot(Scene scene, string name) // sahnede bu adlı kök objeyi bulur
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name)
            {
                return root.transform;
            }
        }

        return null;
    }
}

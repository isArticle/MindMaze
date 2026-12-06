using UnityEditor;
using UnityEngine;

public static class CreatureAISetup
{
    private const string CreaturePrefabPath = "Assets/Prefabs/Creature.prefab";

    public static void Run() // yaratık prefab'ına duyuları (görme + duyma), oyuncuya gürültü kaynağını ekleyip bağlar
    {
        SetupCreaturePrefab();
        SetupPlayerNoise();
    }

    private static void SetupCreaturePrefab() // CreatureSenses'i ekler; duyuları ve gövde collider'ını Creature'a bağlar
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(CreaturePrefabPath);
        Creature creature = contents.GetComponent<Creature>();

        if (creature != null)
        {
            CreatureSenses senses = contents.GetComponent<CreatureSenses>();

            if (senses == null)
            {
                senses = contents.AddComponent<CreatureSenses>();
            }

            Assign(creature, "senses", senses);
            Assign(creature, "body", contents.GetComponent<CapsuleCollider>());
            PrefabUtility.SaveAsPrefabAsset(contents, CreaturePrefabPath);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void SetupPlayerNoise() // oyuncuya PlayerNoise ekleyip adım, hareket ve el bileşenlerine bağlar
    {
        PlayerController player = Object.FindAnyObjectByType<PlayerController>();

        if (player == null)
        {
            return;
        }

        PlayerNoise noise = player.GetComponent<PlayerNoise>();

        if (noise == null)
        {
            noise = Undo.AddComponent<PlayerNoise>(player.gameObject);
        }

        Assign(noise, "headBob", player.GetComponentInChildren<HeadBob>());
        Assign(noise, "controller", player);
        Assign(noise, "hands", player.GetComponent<Hands>());
    }

    private static void Assign(Object owner, string field, Object value) // private serialized alana referans atar
    {
        SerializedObject serialized = new SerializedObject(owner);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedProperties();
    }
}

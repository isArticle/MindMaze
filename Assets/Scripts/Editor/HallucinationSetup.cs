using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class HallucinationSetup
{
    private const string CreaturePrefabPath = "Assets/Prefabs/Creature.prefab";
    private const string PhantomPrefabPath = "Assets/Prefabs/Phantom.prefab";

    public static void Run() // hayalet prefab'ını, hayalet doğurucuyu, sahte sesleri ve akıl sağlığı kamera efektlerini kurar
    {
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();

        if (player == null)
        {
            return;
        }

        PhantomCreature phantomPrefab = GetOrCreatePhantomPrefab();
        SetupPhantomSpawner(player, phantomPrefab);
        SetupHallucinationSounds(player);
        SetupCameraEffects(player);
    }

    private static PhantomCreature GetOrCreatePhantomPrefab() // yaratığın sadece görüntüsünü alıp (collider, AI, ses yok) hayalet prefab'ı yapar
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PhantomPrefabPath);

        if (existing != null)
        {
            return existing.GetComponent<PhantomCreature>();
        }

        GameObject contents = PrefabUtility.LoadPrefabContents(CreaturePrefabPath);
        contents.name = "Phantom";

        foreach (Component component in contents.GetComponentsInChildren<Component>(true))
        {
            bool keep = component is Transform || component is MeshFilter || component is MeshRenderer;

            if (!keep)
            {
                Object.DestroyImmediate(component);
            }
        }

        foreach (MeshRenderer renderer in contents.GetComponentsInChildren<MeshRenderer>(true))
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        contents.AddComponent<PhantomCreature>();
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(contents, PhantomPrefabPath);
        PrefabUtility.UnloadPrefabContents(contents);
        return saved.GetComponent<PhantomCreature>();
    }

    private static void SetupPhantomSpawner(PlayerController player, PhantomCreature phantomPrefab) // CreatureSpawner objesine hayalet doğurucuyu ekleyip bağlar
    {
        CreatureSpawner creatureSpawner = Object.FindFirstObjectByType<CreatureSpawner>();

        if (creatureSpawner == null)
        {
            return;
        }

        PhantomSpawner spawner = GetOrAdd<PhantomSpawner>(creatureSpawner.gameObject);
        Assign(spawner, "playerCamera", player.GetComponentInChildren<Camera>());
        Assign(spawner, "phantomPrefab", phantomPrefab);
        Assign(spawner, "creatureSpawner", creatureSpawner);
    }

    private static void SetupHallucinationSounds(PlayerController player) // AudioManager objesine sahte sesleri ekleyip oyuncuya bağlar
    {
        AudioManager manager = Object.FindFirstObjectByType<AudioManager>();

        if (manager == null)
        {
            return;
        }

        HallucinationSounds sounds = GetOrAdd<HallucinationSounds>(manager.gameObject);
        Assign(sounds, "player", player.transform);
    }

    private static void SetupCameraEffects(PlayerController player) // PlayerCam'e akıl sağlığına bağlı kamera efektlerini ekler
    {
        Transform playerCam = player.transform.Find("CameraPivot/PlayerCam");

        if (playerCam == null)
        {
            return;
        }

        SanityCameraEffects effects = GetOrAdd<SanityCameraEffects>(playerCam.gameObject);
        Assign(effects, "virtualCamera", playerCam.GetComponent<CinemachineCamera>());
    }

    private static T GetOrAdd<T>(GameObject target) where T : Component // bileşen varsa onu verir, yoksa ekler
    {
        T component = target.GetComponent<T>();
        return component != null ? component : Undo.AddComponent<T>(target);
    }

    private static void Assign(Object owner, string field, Object value) // private serialized alana referans atar
    {
        SerializedObject serialized = new SerializedObject(owner);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedProperties();
    }
}

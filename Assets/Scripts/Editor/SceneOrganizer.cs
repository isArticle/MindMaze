using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneOrganizer
{
    [MenuItem("Tools/Setup/Sahneyi Kur ve Düzenle")]
    private static void Run() // her aşamanın sahne kurulumunu yapar, sonra hiyerarşiyi düzenli gruplara ayırır
    {
        Scene scene = SceneManager.GetActiveScene();
        GameObject player = FindRoot(scene, "Player1") ?? FindRoot(scene, "Player");

        if (player == null)
        {
            Debug.LogError("Düzenleme: Player objesi bulunamadı.");
            return;
        }

        Rename(player, "Player");
        NavigationSetup.Run(scene);
        PlayerFeelSetup.Run();
        AudioSetup.Run();
        OrganizeAudio(scene, player);
        OrganizePlayer(player);
        OrganizeEnvironment(scene);
        AtmosphereSetup.Run(scene);
        CreatureNavSetup.Run(scene);
        HallucinationSetup.Run();
        CreatureAISetup.Run();
        CreatureGaitSetup.Run();
        HidingSetup.Run();
        TorchSetup.Run();
        SkillUiSetup.Run();
        BalanceSetup.Run();
        PuzzleSetup.Run(scene);
        NoteUiSetup.Run();
        DiegeticUiSetup.Run();
        FinaleSetup.Run(scene);
        MenuSetup.Run();
        ChalkSetup.Run();
        PhysicsSetup.Run();
        WallTorchSetup.Run();
        PresentationSetup.Run();
        BaseDecorSetup.Run();
        AudioEnvironmentSetup.Run();
        AssetHubSetup.Run(scene);
        OrganizeItems(scene);
        OrganizeObjectives(scene);
        OrganizeUI(scene);
        OrderRoots(scene, "Managers", "Player", "Environment", "Items", "Objectives", "UI");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Sahne kuruldu, hiyerarşi düzenlendi ve kaydedildi.");
    }

    private static void OrganizeAudio(Scene scene, GameObject player) // AudioManager'ın kaynaklarını Ambience/Heartbeat/Effects alt objelerine taşır, SoundEffects objesini siler
    {
        AudioManager manager = Object.FindAnyObjectByType<AudioManager>();

        if (manager == null || manager.transform.Find("Heartbeat") != null)
        {
            return;
        }

        SerializedObject serialized = new SerializedObject(manager);
        AudioSource oldHeartbeat = serialized.FindProperty("heartbeatSource").objectReferenceValue as AudioSource;
        AudioSource oldAmbience = FindAmbience(manager, oldHeartbeat);
        GameObject oldEffectsHolder = FindChildAnywhere(scene, "SoundEffects");
        AudioSource oldEffects = oldEffectsHolder != null ? oldEffectsHolder.GetComponent<AudioSource>() : null;

        CreateSourceChild(manager.transform, "Ambience", oldAmbience);
        AudioSource heartbeat = CreateSourceChild(manager.transform, "Heartbeat", oldHeartbeat);
        AudioSource effects = CreateSourceChild(manager.transform, "Effects", oldEffects);

        serialized.FindProperty("heartbeatSource").objectReferenceValue = heartbeat;
        serialized.FindProperty("effectsSource").objectReferenceValue = effects;
        serialized.FindProperty("playerHealth").objectReferenceValue = player.GetComponent<Health>();
        serialized.FindProperty("hands").objectReferenceValue = player.GetComponent<Hands>();
        serialized.ApplyModifiedProperties();

        foreach (AudioSource old in manager.GetComponents<AudioSource>())
        {
            Undo.DestroyObjectImmediate(old);
        }

        if (oldEffectsHolder != null)
        {
            Undo.DestroyObjectImmediate(oldEffectsHolder);
        }
    }

    private static AudioSource FindAmbience(AudioManager manager, AudioSource heartbeat) // kalp atışı olmayan, kendiliğinden çalan kaynağı ambiyans sayar
    {
        foreach (AudioSource source in manager.GetComponents<AudioSource>())
        {
            if (source != heartbeat && source.playOnAwake)
            {
                return source;
            }
        }

        return null;
    }

    private static AudioSource CreateSourceChild(Transform parent, string name, AudioSource copyFrom) // ayarları kopyalanmış ses kaynağıyla alt obje oluşturur, kopyalanacak yoksa sessiz 2D kaynak kurar
    {
        GameObject child = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(child, name);
        Undo.SetTransformParent(child.transform, parent, name);
        child.transform.localPosition = Vector3.zero;

        AudioSource source = child.AddComponent<AudioSource>();

        if (copyFrom != null)
        {
            ComponentUtility.CopyComponent(copyFrom);
            ComponentUtility.PasteComponentValues(source);
        }
        else
        {
            source.playOnAwake = false;
            source.spatialBlend = 0f;
        }

        return source;
    }

    private static void OrganizePlayer(GameObject player) // sanal kamerayı gerçek kameranın hemen altına sıralar
    {
        Transform pivot = player.transform.Find("CameraPivot");
        Transform playerCam = pivot != null ? pivot.Find("PlayerCam") : null;

        if (playerCam != null)
        {
            Undo.SetSiblingIndex(playerCam, 1, "Order PlayerCam");
        }
    }

    private static void OrganizeEnvironment(Scene scene) // çevre grubunun adını düzeltir, duvar meşalelerini kendi grubuna toplar
    {
        GameObject environment = FindRoot(scene, "Enviroment") ?? GetOrCreateRoot(scene, "Environment");
        Rename(environment, "Environment");

        Transform volume = environment.transform.Find("Lighting/SanityVolume");

        if (volume != null)
        {
            Rename(volume.gameObject, "GlobalVolume");
        }

        Transform wallTorches = GetOrCreateChild(environment.transform, "WallTorches");
        foreach (WallTorch torch in Object.FindObjectsByType<WallTorch>())
        {
            Undo.SetTransformParent(torch.transform, wallTorches, "Group Wall Torches");
        }
    }

    private static void OrganizeItems(Scene scene) // yerdeki eşyaları türüne göre alt gruplara ayırır
    {
        GameObject items = FindRoot(scene, "Loots") ?? GetOrCreateRoot(scene, "Items");
        Rename(items, "Items");

        MoveItems("Torch_World", GetOrCreateChild(items.transform, "Torches"));
        MoveItems("Pill_World", GetOrCreateChild(items.transform, "Pills"));
        MoveItems("Seal_World", GetOrCreateChild(items.transform, "Seals"));
        MoveItems("Compass_World", GetOrCreateChild(items.transform, "Compasses"));
    }

    private static void OrganizeObjectives(Scene scene) // mühür yuvalarını Objectives grubuna toplar
    {
        Transform objectives = GetOrCreateRoot(scene, "Objectives").transform;

        foreach (SealSocket socket in Object.FindObjectsByType<SealSocket>())
        {
            if (!socket.transform.IsChildOf(objectives))
            {
                Undo.SetTransformParent(socket.transform, objectives, "Move Socket");
            }
        }
    }

    private static void OrganizeUI(Scene scene) // kazanma ekranındaki yanlış adlı yazıyı düzeltir
    {
        GameObject ui = FindRoot(scene, "UI");
        Transform winText = ui != null ? ui.transform.Find("Canvas/WinScreen/DeathText") : null;

        if (winText != null)
        {
            Rename(winText.gameObject, "WinText");
        }
    }

    private static void MoveItems(string prefix, Transform group) // adı bu önekle başlayan yerdeki eşyaları gruba taşır
    {
        foreach (WorldItem item in Object.FindObjectsByType<WorldItem>())
        {
            if (item.name.StartsWith(prefix))
            {
                Undo.SetTransformParent(item.transform, group, "Group " + prefix);
            }
        }
    }

    private static void OrderRoots(Scene scene, params string[] names) // kök objeleri verilen sıraya dizer
    {
        for (int i = 0; i < names.Length; i++)
        {
            GameObject root = FindRoot(scene, names[i]);

            if (root != null)
            {
                Undo.SetSiblingIndex(root.transform, i, "Order Roots");
            }
        }
    }

    private static GameObject FindRoot(Scene scene, string name) // sahnede bu adlı kök objeyi bulur, yoksa null
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name)
            {
                return root;
            }
        }

        return null;
    }

    private static GameObject FindChildAnywhere(Scene scene, string name) // sahnenin her yerinde bu adlı objeyi bulur
    {
        foreach (Transform each in Object.FindObjectsByType<Transform>())
        {
            if (each.name == name && each.gameObject.scene == scene)
            {
                return each.gameObject;
            }
        }

        return null;
    }

    private static GameObject GetOrCreateRoot(Scene scene, string name) // kök grup varsa verir, yoksa oluşturur
    {
        GameObject root = FindRoot(scene, name);

        if (root == null)
        {
            root = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(root, name);
        }

        return root;
    }

    private static Transform GetOrCreateChild(Transform parent, string name) // alt grup varsa verir, yoksa oluşturur
    {
        Transform child = parent.Find(name);

        if (child != null)
        {
            return child;
        }

        GameObject created = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(created, name);
        Undo.SetTransformParent(created.transform, parent, name);
        return created.transform;
    }

    private static void Rename(GameObject target, string name) // objenin adını geri alınabilir şekilde değiştirir
    {
        Undo.RecordObject(target, "Rename");
        target.name = name;
    }
}

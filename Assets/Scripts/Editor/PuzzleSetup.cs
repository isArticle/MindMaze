using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PuzzleSetup
{
    private const string RootName = "PuzzleRooms";
    private const string TorchPath = "Assets/ScriptableObjects/Torch.asset";

    public static void Run(Scene scene) // anı mühürlerini, Y odasındaki yuvaları ve bulmaca odalarını kurar; var olan odaya dokunmaz
    {
        GameObject maze = GameObject.Find("Maze");

        if (maze == null)
        {
            Debug.LogWarning("Bulmaca kurulumu: Maze objesi yok, önce Tools > Maze Builder çalıştırılmalı.");
            return;
        }

        Transform objectives = FindOrCreateRoot(scene, "Objectives");
        SealData[] seals = SealSetup.Run();
        BuildSockets(maze.transform, objectives, seals);

        bool isFirstRun = objectives.Find(RootName) == null;
        Transform rooms = PuzzleParts.Group(objectives, RootName);

        if (isFirstRun)
        {
            RemoveStraySeals();
        }

        ItemData torch = AssetDatabase.LoadAssetAtPath<ItemData>(TorchPath);
        ItemData[] memories = MemoryItemSetup.Run();
        BuildLightRoom(maze.transform, rooms, seals[0], torch);
        BuildPlateRoom(maze.transform, rooms, seals[1], memories);
        BuildSymbolRoom(maze.transform, rooms, seals[2]);
        BuildNightmareRoom(maze.transform, rooms, seals[3]);
        BuildNotes(maze.transform, rooms);
        AudioSetup.AssignBeacons(rooms);
        WriteSpawnerPool();
    }

    private static Transform FindOrCreateRoot(Scene scene, string name) // sahnede bu adlı kök grubu verir, yoksa oluşturur
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name)
            {
                return root.transform;
            }
        }

        GameObject created = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(created, name);
        return created.transform;
    }

    private static void RemoveStraySeals() // elle konmuş eski mühürleri siler; yenileri bulmaca odalarında kurulur
    {
        foreach (WorldItem item in Object.FindObjectsByType<WorldItem>())
        {
            if (item.Item is SealData && !item.transform.IsChildOf(GameObject.Find("Objectives").transform))
            {
                Undo.DestroyObjectImmediate(item.gameObject);
            }
        }
    }

    private static void BuildSockets(Transform maze, Transform objectives, SealData[] seals) // Y odasına dört mühür yuvasını dizer (var olan yuva birincisi olur, diğerleri kopyası)
    {
        SealSocket[] existing = Object.FindObjectsByType<SealSocket>();

        if (existing.Length == 0 || !RoomLayout.TryGetRoom('Y', maze, out RoomInfo room))
        {
            return;
        }

        if (existing.Length < seals.Length)
        {
            CreateSockets(existing[0], objectives, room, seals);
        }

        WireWinCondition(Object.FindObjectsByType<SealSocket>());
    }

    private static void CreateSockets(SealSocket template, Transform objectives, RoomInfo room, SealData[] seals) // yuvaları batı duvarı boyunca sıralar, her birine mührünü ve rengini verir
    {
        Transform group = PuzzleParts.Group(objectives, "Sockets");
        float height = template.transform.position.y;

        for (int i = 0; i < seals.Length; i++)
        {
            SealSocket socket = i == 0 ? template : Object.Instantiate(template.gameObject).GetComponent<SealSocket>();
            socket.name = "SealSocket_" + SealSetup.Keys[i];
            socket.transform.SetParent(group, true);
            socket.transform.position = room.Center + new Vector3(-8.5f, height, -6f + 4f * i);

            SerializedObject serialized = new SerializedObject(socket);
            serialized.FindProperty("requiredSeal").objectReferenceValue = seals[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();

            PaintPlacedSeal(socket, SealSetup.MaterialOf(i));
            PuzzleParts.Label(group, socket.transform.position + Vector3.up * 1.4f, SealSetup.Keys[i], 3f, Vector3.right);
        }
    }

    private static void PaintPlacedSeal(SealSocket socket, Material material) // yuvaya takılınca görünen mührü mührün rengine boyar
    {
        Transform visual = socket.transform.Find("PlacedSeal");

        if (visual != null)
        {
            foreach (MeshRenderer renderer in visual.GetComponentsInChildren<MeshRenderer>(true))
            {
                renderer.sharedMaterial = material;
            }
        }
    }

    private static void WireWinCondition(SealSocket[] sockets) // kazanma için tüm yuvaların dolması gerektiğini yöneticiye bildirir
    {
        GameManager manager = Object.FindAnyObjectByType<GameManager>();

        if (manager == null)
        {
            return;
        }

        SerializedObject serialized = new SerializedObject(manager);
        SerializedProperty list = serialized.FindProperty("sockets");
        list.arraySize = sockets.Length;

        for (int i = 0; i < sockets.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = sockets[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildLightRoom(Transform maze, Transform rooms, SealData seal, ItemData torch) // 1. anı odası: dört mangal doğru sırayla meşaleyle yakılınca mühür ortaya çıkar
    {
        if (rooms.Find("LightRoom") != null || !RoomLayout.TryGetRoom('a', maze, out RoomInfo room))
        {
            return;
        }

        Transform root = PuzzleParts.Group(rooms, "LightRoom");
        string[] labels = { "Window Lamp", "Door Lamp", "Bed Lamp", "Stairs Lamp" };
        PuzzleBrazier[] braziers = new PuzzleBrazier[labels.Length];

        for (int i = 0; i < labels.Length; i++)
        {
            Vector3 position = room.Center - room.Door * 6f + room.Right * (-4.5f + 3f * i);
            braziers[i] = PuzzleParts.Brazier(root, position, labels[i], room.Door, torch);
        }

        TorchSequencePuzzle puzzle = root.gameObject.AddComponent<TorchSequencePuzzle>();
        SerializedObject serialized = new SerializedObject(puzzle);
        SerializedProperty order = serialized.FindProperty("order");
        int[] solution = { 1, 3, 0, 2 };
        order.arraySize = solution.Length;

        for (int i = 0; i < solution.Length; i++)
        {
            order.GetArrayElementAtIndex(i).objectReferenceValue = braziers[solution[i]];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        PuzzleParts.Pedestal(root, room.Center, seal, puzzle);
        PuzzleParts.NoteStand(root, room.Center + room.Door * 5f + room.Right * 5.5f, "note_2");
        Decorate(root, room, new Color(1f, 0.7f, 0.3f));
    }

    private static void Decorate(Transform root, RoomInfo room, Color accent) // odaya uzaktan duyulan uğultu kaynağını ve kendi renginde hafif ışığı koyar
    {
        PuzzleParts.Beacon(root, room.Center);
        PuzzleParts.Accent(root, room.Center, accent);
    }

    private static void BuildPlateRoom(Transform maze, Transform rooms, SealData seal, ItemData[] memories) // 2. anı odası: telefon, resim ve hediye doğru plakalara konunca mühür ortaya çıkar; eşyalar labirente dağılır
    {
        if (rooms.Find("PlateRoom") != null || !RoomLayout.TryGetRoom('b', maze, out RoomInfo room))
        {
            return;
        }

        Transform root = PuzzleParts.Group(rooms, "PlateRoom");
        string[] labels = { "Candles", "Bell", "Eye" };
        int[] required = { 2, 0, 1 };
        ItemPlate[] plates = new ItemPlate[labels.Length];

        for (int i = 0; i < labels.Length; i++)
        {
            Vector3 position = room.Center - room.Door * 6f + room.Right * (-4f + 4f * i);
            plates[i] = PuzzleParts.Plate(root, position, labels[i], memories[required[i]], MemoryItemSetup.ColorOf(required[i]), room.Door);
        }

        PressurePlatePuzzle puzzle = root.gameObject.AddComponent<PressurePlatePuzzle>();
        SerializedObject serialized = new SerializedObject(puzzle);
        SerializedProperty list = serialized.FindProperty("plates");
        list.arraySize = plates.Length;

        for (int i = 0; i < plates.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = plates[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        PuzzleParts.Pedestal(root, room.Center, seal, puzzle);
        PuzzleParts.NoteStand(root, room.Center + room.Door * 5f + room.Right * 5.5f, "note_3");
        Decorate(root, room, new Color(0.35f, 0.55f, 1f));
        ScatterMemories(maze, memories);
    }

    private static void ScatterMemories(Transform maze, ItemData[] memories) // telefon, resim ve hediyeyi uzak ödül noktalarına bırakır
    {
        GameObject items = GameObject.Find("Items");
        Transform group = items != null ? PuzzleParts.Group(items.transform, "Memories") : null;
        List<Vector3> spots = ReserveSpots(maze, 5);

        for (int i = 0; i < memories.Length && i + 2 < spots.Count; i++)
        {
            GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(memories[i].WorldPrefab.gameObject, group);
            item.name = "Memory_" + MemoryItemSetup.Keys[i];
            item.transform.position = spots[i + 2] + Vector3.up * 0.05f;
        }
    }

    private static void BuildSymbolRoom(Transform maze, Transform rooms, SealData seal) // 3. anı odası: dört taş sofradaki oturma düzenine göre çevrilince mühür ortaya çıkar
    {
        if (rooms.Find("SymbolRoom") != null || !RoomLayout.TryGetRoom('c', maze, out RoomInfo room))
        {
            return;
        }

        Transform root = PuzzleParts.Group(rooms, "SymbolRoom");
        Vector3 far = -room.Door;
        Material stone = PuzzleParts.Stone();
        PuzzleParts.Part(PrimitiveType.Cylinder, "Table", root, room.Center + Vector3.up * 0.85f, new Vector3(3f, 0.05f, 3f), stone);
        PuzzleParts.Part(PrimitiveType.Cylinder, "TableLeg", root, room.Center + Vector3.up * 0.42f, new Vector3(0.3f, 0.42f, 0.3f), stone);

        GameObject window = PuzzleParts.Part(PrimitiveType.Cube, "Window", root, room.Center + far * 7.4f + Vector3.up * 3.2f, new Vector3(3f, 2f, 0.1f), PuzzleParts.Glow("Puzzle_Window", new Color(0.5f, 0.7f, 1f)));
        window.transform.rotation = Quaternion.LookRotation(far);
        PuzzleParts.RemoveCollider(window);
        BuildCandle(root, room.Center + room.Right * 1f + Vector3.up * 0.88f);

        string[] seats = { "Window seat", "Door seat", "Candle seat", "Last seat" };
        Vector3[] directions = { far, room.Door, room.Right, -room.Right };
        int[] starts = { 1, 0, 3, 2 };
        RotatingStone[] stones = new RotatingStone[seats.Length];

        for (int i = 0; i < seats.Length; i++)
        {
            stones[i] = PuzzleParts.Stone(root, room.Center + directions[i] * 2.6f, seats[i], starts[i], room.Door);
        }

        SymbolPuzzle puzzle = root.gameObject.AddComponent<SymbolPuzzle>();
        SerializedObject serialized = new SerializedObject(puzzle);
        SerializedProperty list = serialized.FindProperty("stones");
        SerializedProperty solution = serialized.FindProperty("solution");
        list.arraySize = stones.Length;
        solution.arraySize = stones.Length;

        for (int i = 0; i < stones.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = stones[i];
            solution.GetArrayElementAtIndex(i).intValue = i;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        PuzzleParts.Pedestal(root, room.Center + far * 5.2f, seal, puzzle);
        PuzzleParts.NoteStand(root, room.Center + room.Door * 5f + room.Right * 5.5f, "note_4");
        Decorate(root, room, new Color(0.4f, 0.9f, 0.5f));
    }

    private static void BuildCandle(Transform root, Vector3 position) // sofra masasındaki mumu kurar
    {
        PuzzleParts.Part(PrimitiveType.Cylinder, "Candle", root, position, new Vector3(0.08f, 0.1f, 0.08f), PuzzleParts.Glow("Puzzle_Wax", new Color(0.9f, 0.85f, 0.7f)));
        GameObject flame = PuzzleParts.Part(PrimitiveType.Sphere, "CandleFlame", root, position + Vector3.up * 0.15f, Vector3.one * 0.08f, PuzzleParts.Glow("Puzzle_Flame", new Color(1f, 0.55f, 0.15f)));
        PuzzleParts.RemoveCollider(flame);
        Light light = flame.AddComponent<Light>();
        light.color = new Color(1f, 0.65f, 0.3f);
        light.range = 3f;
        light.intensity = 0.8f;
        light.shadows = LightShadows.None;
    }

    private static void BuildNightmareRoom(Transform maze, Transform rooms, SealData seal) // 4. anı odası: mühür alınınca kapı kapanır, yaratıklar doğar; süre dolunca kapı açılır
    {
        if (rooms.Find("NightmareRoom") != null || !RoomLayout.TryGetRoom('d', maze, out RoomInfo room))
        {
            return;
        }

        Transform root = PuzzleParts.Group(rooms, "NightmareRoom");
        SealPedestal pedestal = PuzzleParts.Pedestal(root, room.Center, seal, null);
        PuzzleParts.NoteStand(root, room.Center + room.Door * 5f + room.Right * 5.5f, "note_5");
        Decorate(root, room, new Color(0.95f, 0.25f, 0.25f));

        Transform[] points = new Transform[4];

        for (int i = 0; i < points.Length; i++)
        {
            GameObject point = new GameObject("SpawnPoint" + (i + 1));
            point.transform.SetParent(root, false);
            point.transform.position = room.Center + room.Right * (i % 2 == 0 ? 5f : -5f) + room.Door * (i < 2 ? -5f : 2f);
            points[i] = point.transform;
        }

        NightmareRoom nightmare = root.gameObject.AddComponent<NightmareRoom>();
        SerializedObject serialized = new SerializedObject(nightmare);
        serialized.FindProperty("gate").objectReferenceValue = Object.FindAnyObjectByType<NightmareGate>();
        serialized.FindProperty("spawner").objectReferenceValue = Object.FindAnyObjectByType<CreatureSpawner>();
        serialized.FindProperty("memory").objectReferenceValue = seal;
        serialized.FindProperty("center").objectReferenceValue = pedestal.transform;
        SerializedProperty list = serialized.FindProperty("spawnPoints");
        list.arraySize = points.Length;

        for (int i = 0; i < points.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = points[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();

        if (Object.FindAnyObjectByType<NightmareGate>() == null)
        {
            Debug.LogWarning("Kâbus odası: kapı bulunamadı. Tools > Maze Builder ile haritayı yeniden üretip kurulum aracını tekrar çalıştır.");
        }
    }

    private static void WriteSpawnerPool() // kâbus yaratıkları için yaratık havuzunu büyütür
    {
        CreatureSpawner spawner = Object.FindAnyObjectByType<CreatureSpawner>();

        if (spawner != null)
        {
            SerializedObject serialized = new SerializedObject(spawner);
            serialized.FindProperty("poolSize").intValue = Mathf.Max(8, serialized.FindProperty("poolSize").intValue);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void BuildNotes(Transform maze, Transform rooms) // başlangıç notunu kamp ateşinin yanına, iki koridor notunu uzak ödül noktalarına koyar
    {
        if (rooms.Find("Notes") != null)
        {
            return;
        }

        Transform notes = PuzzleParts.Group(rooms, "Notes");
        BaseLight campfire = Object.FindAnyObjectByType<BaseLight>();
        Vector3 start = campfire != null ? campfire.transform.position + new Vector3(-3f, 0f, 0.5f) : new Vector3(-3f, 0f, 0.5f);
        PuzzleParts.NoteStand(notes, new Vector3(start.x, 0f, start.z), "note_1");

        List<Vector3> spots = ReserveSpots(maze, 5);

        for (int i = 0; i < 2 && i < spots.Count; i++)
        {
            PuzzleParts.NoteStand(notes, spots[i], "note_" + (6 + i));
        }
    }

    private static List<Vector3> ReserveSpots(Transform maze, int count) // ödül noktalarından birbirinden ve base'den en uzak olanları sırayla seçer
    {
        List<Vector3> free = RoomLayout.FindAll('r', maze);
        List<Vector3> chosen = new List<Vector3> { Vector3.zero };
        List<Vector3> result = new List<Vector3>();

        while (result.Count < count && free.Count > 0)
        {
            Vector3 best = free[0];
            float bestDistance = -1f;

            foreach (Vector3 spot in free)
            {
                float nearest = float.MaxValue;

                foreach (Vector3 other in chosen)
                {
                    nearest = Mathf.Min(nearest, Vector3.Distance(spot, other));
                }

                if (nearest > bestDistance)
                {
                    bestDistance = nearest;
                    best = spot;
                }
            }

            free.Remove(best);
            chosen.Add(best);
            result.Add(best);
        }

        return result;
    }
}

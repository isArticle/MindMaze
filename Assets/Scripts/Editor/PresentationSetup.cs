using TMPro;
using UnityEditor;
using UnityEngine;

public static class PresentationSetup
{
    private const string ItemFolder = "Assets/ScriptableObjects/";
    private static readonly char[] RoomLetters = { 'a', 'b', 'c', 'd', 'Y' };
    private static readonly string[] RoomNames = { "Light room", "Plate room", "Symbol room", "Nightmare room", "Seal room" };
    private static readonly string[] ItemFiles = { "Torch", "Pill", "Compass", "Item_Chalk", "Item_Phone", "Item_Drawing", "Item_Gift" };
    private static readonly string[] SealFiles = { "Seal", "Seal_Weight", "Seal_Table", "Seal_Road" };

    public static void Run() // F10 test modunu kurar: ışınlanma noktaları, menü yazısı ve altı test sayfası (durum, eşya, mühür, bulmaca, ışınlanma, sistem)
    {
        HUD hud = Object.FindAnyObjectByType<HUD>();
        Canvas canvas = hud != null ? hud.GetComponentInParent<Canvas>(true) : null;
        GameObject maze = GameObject.Find("Maze");
        GameObject managers = GameObject.Find("Managers");

        if (canvas == null || maze == null || managers == null)
        {
            return;
        }

        PresentationMode existing = Object.FindAnyObjectByType<PresentationMode>();

        if (existing != null && existing.GetComponent<TestPage>() != null && existing.GetComponent<FearTestPage>() != null)
        {
            return;
        }

        RemoveOldVersion(existing, canvas, managers);
        Transform[] points = BuildPoints(maze.transform, managers);
        GameObject help = BuildHelp(canvas, out TMP_Text menu, out TMP_Text status);
        BuildComponent(managers, points, help, menu, status);
    }

    private static void RemoveOldVersion(PresentationMode existing, Canvas canvas, GameObject managers) // eski sunum modunun objelerini siler
    {
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing.gameObject);
        }

        Transform oldHelp = canvas.transform.Find("PresentationHelp");
        Transform oldPoints = managers.transform.Find("PresentationPoints");

        if (oldHelp != null)
        {
            Undo.DestroyObjectImmediate(oldHelp.gameObject);
        }

        if (oldPoints != null)
        {
            Undo.DestroyObjectImmediate(oldPoints.gameObject);
        }
    }

    private static Transform[] BuildPoints(Transform maze, GameObject managers) // base, beş oda ve asansör için odaya bakan ışınlanma noktaları koyar
    {
        GameObject holder = new GameObject("PresentationPoints");
        Undo.RegisterCreatedObjectUndo(holder, "PresentationPoints");
        holder.transform.SetParent(managers.transform, false);

        System.Collections.Generic.List<Transform> points = new System.Collections.Generic.List<Transform>();
        points.Add(NewPoint(holder.transform, "Base", new Vector3(0f, 1f, 0f), Quaternion.identity));

        for (int i = 0; i < RoomLetters.Length; i++)
        {
            RoomLayout.TryGetRoom(RoomLetters[i], maze, out RoomInfo room);
            Vector3 position = room.Center + room.Door * 4f + Vector3.up;
            points.Add(NewPoint(holder.transform, RoomNames[i], position, Quaternion.LookRotation(-room.Door)));
        }

        Elevator elevator = Object.FindAnyObjectByType<Elevator>();

        if (elevator != null)
        {
            points.Add(NewPoint(holder.transform, "Elevator", elevator.transform.position + new Vector3(-4.5f, 1f, 0f), Quaternion.LookRotation(Vector3.right)));
        }

        return points.ToArray();
    }

    private static Transform NewPoint(Transform parent, string name, Vector3 position, Quaternion rotation) // adlı bir ışınlanma noktası oluşturur
    {
        GameObject point = new GameObject(name);
        point.transform.SetParent(parent, false);
        point.transform.SetPositionAndRotation(position, rotation);
        return point.transform;
    }

    private static GameObject BuildHelp(Canvas canvas, out TMP_Text menu, out TMP_Text status) // sol üstte numaralı menüyü ve durum satırını gösteren paneli kurar
    {
        GameObject panel = new GameObject("PresentationHelp", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(panel, "PresentationHelp");
        panel.transform.SetParent(canvas.transform, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(30f, -30f);
        rect.sizeDelta = new Vector2(700f, 460f);

        menu = NewLabel(panel.transform, "Menu", new Vector2(0f, 0f), new Vector2(700f, 380f), new Color(0.4f, 1f, 0.6f));
        status = NewLabel(panel.transform, "Status", new Vector2(0f, -400f), new Vector2(700f, 50f), Color.white);
        return panel;
    }

    private static TMP_Text NewLabel(Transform parent, string name, Vector2 position, Vector2 size, Color color) // sol üstten hizalı TMP yazı kurar
    {
        GameObject created = new GameObject(name, typeof(RectTransform));
        created.transform.SetParent(parent, false);
        RectTransform rect = created.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI text = created.AddComponent<TextMeshProUGUI>();
        text.fontSize = 28f;
        text.color = color;
        return text;
    }

    private static void BuildComponent(GameObject managers, Transform[] points, GameObject help, TMP_Text menu, TMP_Text status) // sunum bileşenini ve altı test sayfasını oluşturup bağlar
    {
        GameObject holder = new GameObject("PresentationMode");
        Undo.RegisterCreatedObjectUndo(holder, "PresentationMode");
        holder.transform.SetParent(managers.transform, false);

        Health health = Object.FindAnyObjectByType<Health>();
        Hands hands = Object.FindAnyObjectByType<Hands>();
        PlayerInteractor interactor = Object.FindAnyObjectByType<PlayerInteractor>();

        StateTestPage state = holder.AddComponent<StateTestPage>();
        Wire(state, ("health", health), ("sanity", Object.FindAnyObjectByType<SanitySystem>()), ("spawner", Object.FindAnyObjectByType<CreatureSpawner>()), ("cameraTransform", new SerializedObject(interactor).FindProperty("cameraTransform").objectReferenceValue));

        ItemTestPage items = holder.AddComponent<ItemTestPage>();
        Wire(items, ("hands", hands));
        WireArray(items, "items", Load<ItemData>(ItemFiles));

        SealTestPage seals = holder.AddComponent<SealTestPage>();
        Wire(seals, ("items", items));
        WireArray(seals, "seals", Load<SealData>(SealFiles));

        PuzzleTestPage puzzles = holder.AddComponent<PuzzleTestPage>();
        Wire(puzzles, ("nightmare", Object.FindAnyObjectByType<NightmareRoom>()));
        WireArray(puzzles, "puzzles", new Object[] { Object.FindAnyObjectByType<TorchSequencePuzzle>(), Object.FindAnyObjectByType<PressurePlatePuzzle>(), Object.FindAnyObjectByType<SymbolPuzzle>() });

        TeleportTestPage teleport = holder.AddComponent<TeleportTestPage>();
        Wire(teleport, ("controller", Object.FindAnyObjectByType<PlayerController>()), ("look", Object.FindAnyObjectByType<PlayerLook>()));
        WireArray(teleport, "points", points);

        FearTestPage fear = holder.AddComponent<FearTestPage>();
        Wire(fear, ("phantoms", Object.FindAnyObjectByType<PhantomSpawner>()));

        SystemTestPage system = holder.AddComponent<SystemTestPage>();
        Wire(system, ("health", health), ("stamina", Object.FindAnyObjectByType<Stamina>()));

        PresentationMode mode = holder.AddComponent<PresentationMode>();
        Wire(mode, ("helpPanel", help), ("menuLabel", menu), ("statusLabel", status));
        WireArray(mode, "pages", new Object[] { state, fear, items, seals, puzzles, teleport, system });
    }

    private static T[] Load<T>(string[] files) where T : Object // asset dosyalarını adlarından yükler, bulunamayanları atlar
    {
        System.Collections.Generic.List<T> loaded = new System.Collections.Generic.List<T>();

        foreach (string file in files)
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(ItemFolder + file + ".asset");

            if (asset != null)
            {
                loaded.Add(asset);
            }
        }

        return loaded.ToArray();
    }

    private static void Wire(Object target, params (string field, Object value)[] values) // bileşenin alanlarına referansları yazar
    {
        SerializedObject serialized = new SerializedObject(target);

        foreach ((string field, Object value) in values)
        {
            serialized.FindProperty(field).objectReferenceValue = value;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void WireArray(Object target, string field, Object[] values) // bileşenin dizi alanına referansları yazar
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty list = serialized.FindProperty(field);
        list.arraySize = values.Length;

        for (int i = 0; i < values.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

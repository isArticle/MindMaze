using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class FinaleSetup
{
    private static readonly Vector3 ElevatorOffset = new Vector3(12f, 0f, 6f);

    public static void Run(Scene scene) // oyun yöneticisinin bağlantılarını, kızaran gökyüzünü, beyaz perdeyi, kazanma ekranını ve base'deki asansörü kurar
    {
        HUD hud = Object.FindAnyObjectByType<HUD>();
        Canvas canvas = hud != null ? hud.GetComponentInParent<Canvas>(true) : null;

        WireGameManager();
        BuildSkyMood();

        if (canvas == null)
        {
            return;
        }

        Image fade = BuildWhiteFade(canvas);
        BuildWinScreen(canvas);
        BuildElevator(fade);
    }

    private static void WireGameManager() // yeniden doğma için enerji, akıl sağlığı ve el bileşenlerini yöneticiye bağlar
    {
        GameManager manager = Object.FindAnyObjectByType<GameManager>();

        if (manager == null)
        {
            return;
        }

        SerializedObject serialized = new SerializedObject(manager);
        serialized.FindProperty("stamina").objectReferenceValue = Object.FindAnyObjectByType<Stamina>();
        serialized.FindProperty("sanity").objectReferenceValue = Object.FindAnyObjectByType<SanitySystem>();
        serialized.FindProperty("hands").objectReferenceValue = Object.FindAnyObjectByType<Hands>();
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildSkyMood() // anı sayısına göre gökyüzünü ve ay ışığını kızartan bileşeni Lighting altına koyar
    {
        GameObject moon = GameObject.Find("Moonlight");

        if (moon == null || Object.FindAnyObjectByType<SkyMood>() != null)
        {
            return;
        }

        GameObject holder = new GameObject("SkyMood");
        Undo.RegisterCreatedObjectUndo(holder, "SkyMood");
        holder.transform.SetParent(moon.transform.parent, false);

        SkyMood mood = holder.AddComponent<SkyMood>();
        SerializedObject serialized = new SerializedObject(mood);
        serialized.FindProperty("moonlight").objectReferenceValue = moon.GetComponent<Light>();
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Image BuildWhiteFade(Canvas canvas) // iniş sırasında ekranı beyaza çeviren saydam perdeyi kurar
    {
        Transform existing = canvas.transform.Find("WhiteFade");

        if (existing != null)
        {
            return existing.GetComponent<Image>();
        }

        GameObject fade = new GameObject("WhiteFade", typeof(RectTransform), typeof(Image));
        Undo.RegisterCreatedObjectUndo(fade, "WhiteFade");
        fade.transform.SetParent(canvas.transform, false);

        RectTransform rect = fade.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = fade.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0f);
        image.raycastTarget = false;

        Transform win = canvas.transform.Find("WinScreen");

        if (win != null)
        {
            fade.transform.SetSiblingIndex(win.GetSiblingIndex());
        }

        return image;
    }

    private static void BuildWinScreen(Canvas canvas) // kazanma ekranını beyaz yapar, yazıyı Lily'nin "You came." sözüne çevirir
    {
        Transform win = canvas.transform.Find("WinScreen");
        Transform text = win != null ? win.Find("WinText") : null;

        if (win == null || text == null || text.GetComponent<LocalizedLabel>() != null)
        {
            return;
        }

        Image background = win.GetComponent<Image>();

        if (background != null)
        {
            background.color = Color.white;
        }

        TMP_Text label = text.GetComponent<TMP_Text>();
        label.color = new Color(0.15f, 0.15f, 0.2f);

        LocalizedLabel localized = text.gameObject.AddComponent<LocalizedLabel>();
        SerializedObject serialized = new SerializedObject(localized);
        serialized.FindProperty("label").objectReferenceValue = label;
        serialized.FindProperty("key").stringValue = "win_line";
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildElevator(Image fade) // base'in doğu duvarına, tüm anılar yerine konunca açılan greybox asansörü kurar
    {
        if (Object.FindAnyObjectByType<Elevator>() != null || !RoomLayout.TryGetRoom('B', GameObject.Find("Maze").transform, out RoomInfo baseRoom))
        {
            return;
        }

        GameObject environment = GameObject.Find("Environment");
        Vector3 position = baseRoom.Center + ElevatorOffset;
        GameObject root = new GameObject("Elevator");
        Undo.RegisterCreatedObjectUndo(root, "Elevator");
        root.transform.SetParent(environment != null ? environment.transform : null, false);
        root.transform.position = position;

        Material metal = MazeParts.LitMaterial("Assets/Materials/Elevator_Metal.mat", new Color(0.35f, 0.36f, 0.38f));
        Transform parts = root.transform;
        PuzzleParts.Part(PrimitiveType.Cube, "SideLeft", parts, new Vector3(0f, 1.6f, -1.4f), new Vector3(3f, 3.2f, 0.2f), metal);
        PuzzleParts.Part(PrimitiveType.Cube, "SideRight", parts, new Vector3(0f, 1.6f, 1.4f), new Vector3(3f, 3.2f, 0.2f), metal);
        PuzzleParts.Part(PrimitiveType.Cube, "Ceiling", parts, new Vector3(0f, 3.3f, 0f), new Vector3(3f, 0.2f, 3f), metal);
        PuzzleParts.Part(PrimitiveType.Cube, "Floor", parts, new Vector3(0f, 0.05f, 0f), new Vector3(3f, 0.1f, 3f), PuzzleParts.Stone());
        Transform leftDoor = PuzzleParts.Part(PrimitiveType.Cube, "DoorLeft", parts, new Vector3(-1.6f, 1.5f, -0.7f), new Vector3(0.15f, 3f, 1.4f), metal).transform;
        Transform rightDoor = PuzzleParts.Part(PrimitiveType.Cube, "DoorRight", parts, new Vector3(-1.6f, 1.5f, 0.7f), new Vector3(0.15f, 3f, 1.4f), metal).transform;

        Material closed = PuzzleParts.Glow("Elevator_Closed", new Color(0.8f, 0.1f, 0.1f));
        Material open = PuzzleParts.Glow("Elevator_Open", new Color(0.2f, 0.9f, 0.4f));
        GameObject indicator = PuzzleParts.Part(PrimitiveType.Sphere, "Indicator", parts, new Vector3(1.4f, 1.7f, 0f), Vector3.one * 0.12f, closed);
        PuzzleParts.RemoveCollider(indicator);
        GameObject buttonPanel = PuzzleParts.Part(PrimitiveType.Cube, "ButtonPanel", parts, new Vector3(1.4f, 1.3f, 0f), new Vector3(0.1f, 0.3f, 0.25f), PuzzleParts.Stone());
        AddLight(parts);

        GameObject note = PuzzleParts.NoteStand(parts, position + new Vector3(-3.5f, 0f, 0f), "note_8");
        Elevator elevator = root.AddComponent<Elevator>();
        WireElevator(elevator, leftDoor, rightDoor, note, indicator.GetComponent<Renderer>(), closed, open, fade);

        ElevatorButton button = buttonPanel.AddComponent<ElevatorButton>();
        SerializedObject buttonSerialized = new SerializedObject(button);
        buttonSerialized.FindProperty("elevator").objectReferenceValue = elevator;
        buttonSerialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AddLight(Transform parent) // kabinin içine sıcak, akıl sağlığını etkilemeyen küçük bir ışık koyar
    {
        GameObject holder = new GameObject("CabinLight");
        holder.transform.SetParent(parent, false);
        holder.transform.localPosition = new Vector3(0f, 2.9f, 0f);
        Light light = holder.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.85f, 0.6f);
        light.range = 5f;
        light.intensity = 1.2f;
        light.shadows = LightShadows.None;
    }

    private static void WireElevator(Elevator elevator, Transform leftDoor, Transform rightDoor, GameObject note, Renderer indicator, Material closed, Material open, Image fade) // asansörün kapı, not, gösterge, oyuncu ve perde bağlantılarını yazar
    {
        SerializedObject serialized = new SerializedObject(elevator);
        serialized.FindProperty("leftDoor").objectReferenceValue = leftDoor;
        serialized.FindProperty("rightDoor").objectReferenceValue = rightDoor;
        serialized.FindProperty("finaleNote").objectReferenceValue = note;
        serialized.FindProperty("indicator").objectReferenceValue = indicator;
        serialized.FindProperty("closedMaterial").objectReferenceValue = closed;
        serialized.FindProperty("openMaterial").objectReferenceValue = open;
        serialized.FindProperty("controller").objectReferenceValue = Object.FindAnyObjectByType<PlayerController>();
        serialized.FindProperty("look").objectReferenceValue = Object.FindAnyObjectByType<PlayerLook>();
        serialized.FindProperty("whiteFade").objectReferenceValue = fade;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

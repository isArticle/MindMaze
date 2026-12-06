using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static class DiegeticUiSetup
{
    private const string PrefabFolder = "Assets/Prefabs";
    private const string CompassPath = "Assets/Prefabs/Compass_Held.prefab";
    private const string WallTorchPath = "Assets/Prefabs/WallTorch.prefab";

    [MenuItem("Tools/Setup/Classic HUD Aç-Kapat")]
    private static void ToggleClassicHud() // eski bar ve yazılı arayüzü açıp kapatır (ayar menüsü gelene kadar)
    {
        GameSettings.SetClassicHud(!GameSettings.ClassicHud);
        Debug.Log("Classic HUD: " + (GameSettings.ClassicHud ? "açık" : "kapalı"));
    }

    public static void Run() // beden tepkilerini, nesne parlamasını, basılı tutma görüntülerini, pusula ışıklarını ve tebeşir yazılarını kurar
    {
        HUD hud = Object.FindAnyObjectByType<HUD>();
        Canvas canvas = hud != null ? hud.GetComponentInParent<Canvas>(true) : null;
        Health health = Object.FindAnyObjectByType<Health>();

        if (canvas == null || health == null)
        {
            return;
        }

        Volume volume = new SerializedObject(hud).FindProperty("volume").objectReferenceValue as Volume;
        WireHud(hud, canvas);
        BuildHealthEdges(canvas, health, volume);
        BuildEyelids(canvas);
        BuildHighlight();
        BuildHoldVisuals();
        BuildCompassLights();
        BuildChalk();
    }

    private static void WireHud(HUD hud, Canvas canvas) // eski arayüz parçalarını HUD'a bağlar, mühür sayacı yazısını kurar
    {
        SerializedObject serialized = new SerializedObject(hud);
        serialized.FindProperty("statusBars").objectReferenceValue = ChildObject(canvas.transform, "StatusBars");
        serialized.FindProperty("crosshair").objectReferenceValue = ChildObject(canvas.transform, "CenterHUD/Crosshair");

        if (serialized.FindProperty("sealCounter").objectReferenceValue == null)
        {
            GameObject counter = NewUi("SealCounter", canvas.transform);
            RectTransform rect = counter.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.anchoredPosition = new Vector2(-30f, -30f);
            rect.sizeDelta = new Vector2(300f, 60f);
            TextMeshProUGUI text = counter.AddComponent<TextMeshProUGUI>();
            text.fontSize = 32f;
            text.alignment = TextAlignmentOptions.Right;
            serialized.FindProperty("sealCounter").objectReferenceValue = text;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject ChildObject(Transform parent, string path) // alt objeyi yoldan bulur, yoksa null verir
    {
        Transform found = parent.Find(path);
        return found != null ? found.gameObject : null;
    }

    private static void BuildHealthEdges(Canvas canvas, Health health, Volume volume) // can azalınca kızaran kenarları ve renk solmasını kurar
    {
        if (canvas.GetComponentInChildren<HealthVignette>(true) != null)
        {
            return;
        }

        if (volume != null && volume.sharedProfile != null && !volume.sharedProfile.TryGet(out ColorAdjustments _))
        {
            ColorAdjustments adjustments = volume.sharedProfile.Add<ColorAdjustments>(true);
            AssetDatabase.AddObjectToAsset(adjustments, volume.sharedProfile);
            EditorUtility.SetDirty(volume.sharedProfile);
            AssetDatabase.SaveAssets();
        }

        GameObject edges = NewUi("HealthEdges", canvas.transform);
        Stretch(edges.GetComponent<RectTransform>());
        Image image = edges.AddComponent<Image>();
        image.raycastTarget = false;
        edges.transform.SetAsFirstSibling();

        HealthVignette vignette = edges.AddComponent<HealthVignette>();
        SerializedObject serialized = new SerializedObject(vignette);
        serialized.FindProperty("health").objectReferenceValue = health;
        serialized.FindProperty("edges").objectReferenceValue = image;
        serialized.FindProperty("volume").objectReferenceValue = volume;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildEyelids(Canvas canvas) // ölüm ekranına göz kapakları ve monitör düz çizgisini kurar, "Öldün" yazısı sadece eski arayüzde kalır
    {
        Transform death = canvas.transform.Find("DeathScreen");

        if (death == null || death.GetComponent<EyelidScreen>() != null)
        {
            return;
        }

        Image background = death.GetComponent<Image>();

        if (background != null)
        {
            background.color = Color.clear;
        }

        RectTransform top = NewLid("LidTop", death, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
        RectTransform bottom = NewLid("LidBottom", death, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f));

        GameObject line = NewUi("MonitorLine", death);
        RectTransform lineRect = line.GetComponent<RectTransform>();
        lineRect.anchorMin = lineRect.anchorMax = lineRect.pivot = new Vector2(0.5f, 0.5f);
        lineRect.sizeDelta = new Vector2(700f, 4f);
        Image lineImage = line.AddComponent<Image>();

        EyelidScreen screen = death.gameObject.AddComponent<EyelidScreen>();
        SerializedObject serialized = new SerializedObject(screen);
        serialized.FindProperty("topLid").objectReferenceValue = top;
        serialized.FindProperty("bottomLid").objectReferenceValue = bottom;
        serialized.FindProperty("monitorLine").objectReferenceValue = lineImage;
        serialized.FindProperty("classicText").objectReferenceValue = ChildObject(death, "DeathText");
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static RectTransform NewLid(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot) // ekranın üstünden ya da altından inen siyah göz kapağı
    {
        GameObject lid = NewUi(name, parent);
        RectTransform rect = lid.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.sizeDelta = Vector2.zero;
        lid.AddComponent<Image>().color = Color.black;
        return rect;
    }

    private static void BuildHighlight() // bakılan nesneyi parlatan ve yanına tuş işareti koyan bileşeni kurar
    {
        PlayerInteractor interactor = Object.FindAnyObjectByType<PlayerInteractor>();

        if (interactor == null || interactor.GetComponent<InteractHighlight>() != null)
        {
            return;
        }

        GameObject ui = GameObject.Find("UI");
        GameObject holder = new GameObject("InteractHint");
        Undo.RegisterCreatedObjectUndo(holder, "InteractHint");

        if (ui != null)
        {
            holder.transform.SetParent(ui.transform, false);
        }

        TextMeshPro hint = holder.AddComponent<TextMeshPro>();
        hint.fontSize = 2.5f;
        hint.alignment = TextAlignmentOptions.Center;
        hint.color = new Color(1f, 0.9f, 0.65f);
        hint.rectTransform.sizeDelta = new Vector2(4f, 1f);
        holder.SetActive(false);

        InteractHighlight highlight = Undo.AddComponent<InteractHighlight>(interactor.gameObject);
        SerializedObject serialized = new SerializedObject(highlight);
        serialized.FindProperty("cameraTransform").objectReferenceValue = new SerializedObject(interactor).FindProperty("cameraTransform").objectReferenceValue;
        serialized.FindProperty("hint").objectReferenceValue = hint;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildHoldVisuals() // basılı tutmayı nesnenin kendisi göstersin: yuvada mühür iner, duvar meşalesinin alevi büyür, yerdeki eşya kalkar
    {
        foreach (SealSocket socket in Object.FindObjectsByType<SealSocket>())
        {
            AddSocketGhost(socket);
        }

        EditWallTorchPrefab();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
        {
            AddItemHold(AssetDatabase.GUIDToAssetPath(guid));
        }
    }

    private static void AddSocketGhost(SealSocket socket) // yuvaya takılırken yukarıdan inen hayalet mühür ekler
    {
        Transform placed = socket.transform.Find("PlacedSeal");

        if (placed == null || socket.GetComponent<HoldVisual>() != null)
        {
            return;
        }

        GameObject ghost = Object.Instantiate(placed.gameObject, socket.transform);
        ghost.name = "HoldGhost";
        ghost.transform.localPosition = placed.localPosition;
        ghost.transform.localRotation = placed.localRotation;

        foreach (Collider collider in ghost.GetComponentsInChildren<Collider>(true))
        {
            Object.DestroyImmediate(collider);
        }

        ghost.SetActive(false);
        ConfigureHold(socket.gameObject.AddComponent<HoldVisual>(), ghost.transform, Vector3.up * 0.8f, 1f, 0f, 1f, 1f, true, false);
    }

    private static void EditWallTorchPrefab() // duvar meşalesi prefab'ına, yakılırken alevi büyüten bileşeni ekler
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(WallTorchPath);
        Transform flame = FindDeep(contents.transform, "Flame");

        if (flame != null && contents.GetComponent<HoldVisual>() == null)
        {
            ConfigureHold(contents.AddComponent<HoldVisual>(), flame, Vector3.zero, 0f, 0f, 1f, 1.8f, false, false);
            PrefabUtility.SaveAsPrefabAsset(contents, WallTorchPath);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void AddItemHold(string path) // yerdeki eşya prefab'ına, takas için basılı tutulurken eşyayı büyüten bileşeni ekler ya da günceller (varyantlar tabandan alır; yükselirse collider ışından çıkar)
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(path);
        bool isBaseItem = contents.GetComponent<WorldItem>() != null && !PrefabUtility.IsPartOfVariantPrefab(contents);

        if (isBaseItem)
        {
            HoldVisual hold = contents.GetComponent<HoldVisual>() != null ? contents.GetComponent<HoldVisual>() : contents.AddComponent<HoldVisual>();
            ConfigureHold(hold, contents.transform, Vector3.zero, 0f, 0f, 1f, 1.35f, false, true);
            PrefabUtility.SaveAsPrefabAsset(contents, path);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void ConfigureHold(HoldVisual hold, Transform part, Vector3 offset, float startFactor, float endFactor, float scaleStart, float scaleEnd, bool hideAtZero, bool keepBottom) // basılı tutma görüntüsünün parçasını ve hareketini yazar
    {
        SerializedObject serialized = new SerializedObject(hold);
        serialized.FindProperty("part").objectReferenceValue = part;
        serialized.FindProperty("offset").vector3Value = offset;
        serialized.FindProperty("startFactor").floatValue = startFactor;
        serialized.FindProperty("endFactor").floatValue = endFactor;
        serialized.FindProperty("scaleStart").floatValue = scaleStart;
        serialized.FindProperty("scaleEnd").floatValue = scaleEnd;
        serialized.FindProperty("hideAtZero").boolValue = hideAtZero;
        serialized.FindProperty("keepBottom").boolValue = keepBottom;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildCompassLights() // pusula kapağına dört küçük mühür ışığı ekler
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(CompassPath);
        Transform visual = contents.transform.Find("Visual");
        Compass compass = contents.GetComponent<Compass>();

        if (visual != null && compass != null && visual.Find("SealLights") == null)
        {
            Material on = PuzzleParts.Glow("Compass_LightOn", new Color(1f, 0.6f, 0.15f));
            Material off = PuzzleParts.Glow("Compass_LightOff", new Color(0.12f, 0.1f, 0.09f));
            Transform group = PuzzleParts.Group(visual, "SealLights");
            Renderer[] lights = new Renderer[4];

            for (int i = 0; i < lights.Length; i++)
            {
                GameObject light = PuzzleParts.Part(PrimitiveType.Sphere, "Light" + (i + 1), group, new Vector3(-0.03f + 0.02f * i, 0.008f, -0.045f), Vector3.one * 0.014f, off);
                PuzzleParts.RemoveCollider(light);
                lights[i] = light.GetComponent<Renderer>();
            }

            SerializedObject serialized = new SerializedObject(compass);
            SerializedProperty list = serialized.FindProperty("sealLights");
            list.arraySize = lights.Length;

            for (int i = 0; i < lights.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = lights[i];
            }

            serialized.FindProperty("lightOn").objectReferenceValue = on;
            serialized.FindProperty("lightOff").objectReferenceValue = off;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(contents, CompassPath);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void BuildChalk() // base'in duvarlarına, dile göre değişen tebeşir yazılarını (tuşlar ve amaç) yazar
    {
        GameObject environment = GameObject.Find("Environment");
        BaseLight campfire = Object.FindAnyObjectByType<BaseLight>();

        Transform old = environment != null ? environment.transform.Find("Chalk") : null;

        if (environment == null || campfire == null || (old != null && old.childCount == 2))
        {
            return;
        }

        if (old != null)
        {
            Undo.DestroyObjectImmediate(old.gameObject);
        }

        Transform group = PuzzleParts.Group(environment.transform, "Chalk");
        Vector3 center = campfire.transform.position;
        float wall = 13.4f;
        float height = 2.6f;

        Chalk(group, center + new Vector3(-7.5f, height, wall), "chalk_left", Vector3.back);
        Chalk(group, center + new Vector3(7.5f, height, wall), "chalk_right", Vector3.back);
    }

    private static void Chalk(Transform parent, Vector3 position, string key, Vector3 readFrom) // duvara tebeşirle yazılmış gibi görünen, dile bağlı yazı koyar
    {
        TextMeshPro label = PuzzleParts.Label(parent, position, key, 4.5f, readFrom);
        label.color = new Color(0.96f, 0.96f, 0.9f, 0.95f);
        label.rectTransform.sizeDelta = new Vector2(9f, 4f);

        LocalizedLabel localized = label.gameObject.AddComponent<LocalizedLabel>();
        SerializedObject serialized = new SerializedObject(localized);
        serialized.FindProperty("label").objectReferenceValue = label;
        serialized.FindProperty("key").stringValue = key;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Transform FindDeep(Transform root, string name) // altındaki bu adlı ilk objeyi bulur
    {
        foreach (Transform each in root.GetComponentsInChildren<Transform>(true))
        {
            if (each.name == name)
            {
                return each;
            }
        }

        return null;
    }

    private static GameObject NewUi(string name, Transform parent) // ekran arayüzü objesi oluşturur
    {
        GameObject created = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(created, name);
        created.transform.SetParent(parent, false);
        return created;
    }

    private static void Stretch(RectTransform rect) // objeyi üst objenin tamamına yayar
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}

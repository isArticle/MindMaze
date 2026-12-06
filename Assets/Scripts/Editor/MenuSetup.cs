using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class MenuSetup
{
    private static readonly Color PaperColor = new Color(0.9f, 0.86f, 0.73f);
    private static readonly Color InkColor = new Color(0.17f, 0.14f, 0.1f);
    private static readonly Color ButtonColor = new Color(0.8f, 0.74f, 0.6f);

    public static void Run() // ESC menüsünü (eskiz defteri), süre sayacını, ayar uygulayıcıyı ve kazanma ekranı süre yazısını kurar
    {
        HUD hud = Object.FindAnyObjectByType<HUD>();
        Canvas canvas = hud != null ? hud.GetComponentInParent<Canvas>(true) : null;

        if (canvas == null)
        {
            return;
        }

        EnsureUiInput();
        AddManagersParts(hud);
        BuildWinTime(canvas);

        PauseMenu existing = Object.FindAnyObjectByType<PauseMenu>(FindObjectsInactive.Include);

        if (existing == null)
        {
            BuildMenu(canvas);
        }
        else
        {
            EnsureMainMenuButton(existing);
        }
    }

    private static void EnsureUiInput() // yeni Input System ile çalışan arayüz girdi modülünü EventSystem'e koyar (eski modülü kaldırır)
    {
        EventSystem eventSystem = Object.FindAnyObjectByType<EventSystem>();

        if (eventSystem == null || eventSystem.GetComponent<InputSystemUIInputModule>() != null)
        {
            return;
        }

        StandaloneInputModule old = eventSystem.GetComponent<StandaloneInputModule>();

        if (old != null)
        {
            Object.DestroyImmediate(old);
        }

        eventSystem.gameObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    private static void AddManagersParts(HUD hud) // oyun yöneticisinin objesine süre sayacını ve ayar uygulayıcıyı ekler
    {
        GameManager manager = Object.FindAnyObjectByType<GameManager>();

        if (manager == null)
        {
            return;
        }

        if (manager.GetComponent<RunTimer>() == null)
        {
            Undo.AddComponent<RunTimer>(manager.gameObject);
        }

        if (manager.GetComponent<SettingsApplier>() == null)
        {
            SettingsApplier applier = Undo.AddComponent<SettingsApplier>(manager.gameObject);
            SerializedObject serialized = new SerializedObject(applier);
            serialized.FindProperty("volume").objectReferenceValue = new SerializedObject(hud).FindProperty("volume").objectReferenceValue;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void BuildWinTime(Canvas canvas) // kazanma ekranına süre ve en iyi süre yazısını ekler
    {
        Transform win = canvas.transform.Find("WinScreen");

        if (win == null || win.GetComponent<RunSummary>() != null)
        {
            return;
        }

        TextMeshProUGUI label = NewText(win, "WinTime", string.Empty, new Vector2(0f, -140f), new Vector2(700f, 160f), 44f, TextAlignmentOptions.Center);
        label.color = new Color(0.15f, 0.15f, 0.2f);
        RunSummary summary = win.gameObject.AddComponent<RunSummary>();
        SerializedObject serialized = new SerializedObject(summary);
        serialized.FindProperty("label").objectReferenceValue = label;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildMenu(Canvas canvas) // ESC ile açılan eskiz defterini kurar: solda başlık ve en iyi süre, sağda ayarlar
    {
        GameObject root = NewUi("PauseMenu", canvas.transform);
        Stretch(root.GetComponent<RectTransform>());
        root.transform.SetAsLastSibling();

        GameObject book = NewUi("Book", root.transform);
        Stretch(book.GetComponent<RectTransform>());
        book.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

        GameObject pages = NewUi("Pages", book.transform);
        SetRect(pages.GetComponent<RectTransform>(), Vector2.zero, new Vector2(1200f, 720f));
        pages.AddComponent<Image>().color = PaperColor;

        LocalizedText(pages.transform, "Title", "menu_title", new Vector2(-300f, 250f), new Vector2(520f, 100f), 56f, TextAlignmentOptions.Center);
        TextMeshProUGUI best = NewText(pages.transform, "BestTime", string.Empty, new Vector2(-300f, 130f), new Vector2(520f, 60f), 34f, TextAlignmentOptions.Center);

        Slider sensitivity = SliderRow(pages.transform, "menu_mouse", 250f, 0.25f, 2f);
        Slider volume = SliderRow(pages.transform, "menu_volume", 180f, 0f, 1f);
        Slider brightness = SliderRow(pages.transform, "menu_brightness", 110f, -1f, 1f);
        Slider effects = SliderRow(pages.transform, "menu_camera", 40f, 0f, 1f);
        Button language = MakeButton(pages.transform, "Language", "menu_language", -40f, out TMP_Text _);
        Button classic = MakeButton(pages.transform, "ClassicHud", null, -110f, out TMP_Text classicLabel);
        Button resume = MakeButton(pages.transform, "Resume", "menu_resume", -190f, out TMP_Text _);
        Button mainMenu = MakeButton(pages.transform, "MainMenu", "menu_main", -250f, out TMP_Text _);
        Button quit = MakeButton(pages.transform, "Quit", "menu_quit", -310f, out TMP_Text _);

        PauseMenu menu = root.AddComponent<PauseMenu>();
        SerializedObject serialized = new SerializedObject(menu);
        serialized.FindProperty("book").objectReferenceValue = book;
        serialized.FindProperty("controller").objectReferenceValue = Object.FindAnyObjectByType<PlayerController>();
        serialized.FindProperty("look").objectReferenceValue = Object.FindAnyObjectByType<PlayerLook>();
        serialized.FindProperty("sensitivitySlider").objectReferenceValue = sensitivity;
        serialized.FindProperty("volumeSlider").objectReferenceValue = volume;
        serialized.FindProperty("brightnessSlider").objectReferenceValue = brightness;
        serialized.FindProperty("effectsSlider").objectReferenceValue = effects;
        serialized.FindProperty("resumeButton").objectReferenceValue = resume;
        serialized.FindProperty("languageButton").objectReferenceValue = language;
        serialized.FindProperty("classicButton").objectReferenceValue = classic;
        serialized.FindProperty("quitButton").objectReferenceValue = quit;
        serialized.FindProperty("mainMenuButton").objectReferenceValue = mainMenu;
        serialized.FindProperty("classicLabel").objectReferenceValue = classicLabel;
        serialized.FindProperty("bestLabel").objectReferenceValue = best;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void EnsureMainMenuButton(PauseMenu menu) // eski menüye "Ana menüye dön" düğmesini ekler, Çık düğmesini aşağı kaydırır
    {
        SerializedObject serialized = new SerializedObject(menu);
        Transform pages = menu.transform.Find("Book/Pages");

        if (pages == null || serialized.FindProperty("mainMenuButton").objectReferenceValue != null)
        {
            return;
        }

        Button mainMenu = MakeButton(pages, "MainMenu", "menu_main", -250f, out TMP_Text _);
        Transform quit = pages.Find("Button_Quit");

        if (quit != null)
        {
            quit.GetComponent<RectTransform>().anchoredPosition = new Vector2(300f, -310f);
        }

        serialized.FindProperty("mainMenuButton").objectReferenceValue = mainMenu;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Slider SliderRow(Transform parent, string labelKey, float y, float min, float max) // sol sayfada yazısı ve kaydırıcısıyla bir ayar satırı kurar
    {
        LocalizedText(parent, labelKey, labelKey, new Vector2(150f, y), new Vector2(240f, 50f), 34f, TextAlignmentOptions.Left);

        GameObject created = DefaultControls.CreateSlider(new DefaultControls.Resources());
        created.name = "Slider_" + labelKey;
        Undo.RegisterCreatedObjectUndo(created, created.name);
        created.transform.SetParent(parent, false);
        SetRect(created.GetComponent<RectTransform>(), new Vector2(430f, y), new Vector2(250f, 24f));

        Slider slider = created.GetComponent<Slider>();
        slider.minValue = min;
        slider.maxValue = max;
        Tint(created.transform, "Background", new Color(0.55f, 0.5f, 0.4f, 0.6f));
        Tint(created.transform, "Fill Area/Fill", InkColor);
        Tint(created.transform, "Handle Slide Area/Handle", InkColor);
        return slider;
    }

    private static void Tint(Transform root, string path, Color color) // kaydırıcı parçasını verilen renge boyar
    {
        Transform part = root.Find(path);

        if (part != null)
        {
            part.GetComponent<Image>().color = color;
        }
    }

    private static Button MakeButton(Transform parent, string name, string labelKey, float y, out TMP_Text label) // defter renginde düğme kurar; anahtar verilirse yazısı dile göre değişir
    {
        GameObject created = NewUi("Button_" + name, parent);
        SetRect(created.GetComponent<RectTransform>(), new Vector2(300f, y), new Vector2(440f, 56f));
        Image image = created.AddComponent<Image>();
        image.color = ButtonColor;
        Button button = created.AddComponent<Button>();
        button.targetGraphic = image;

        TextMeshProUGUI text = NewText(created.transform, "Label", string.Empty, Vector2.zero, Vector2.zero, 32f, TextAlignmentOptions.Center);
        Stretch(text.rectTransform);

        if (labelKey != null)
        {
            AddLocalized(text, labelKey);
        }

        label = text;
        return button;
    }

    private static TextMeshProUGUI LocalizedText(Transform parent, string name, string key, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment) // dile bağlı yazı kurar
    {
        TextMeshProUGUI text = NewText(parent, name, string.Empty, position, size, fontSize, alignment);
        AddLocalized(text, key);
        return text;
    }

    private static void AddLocalized(TextMeshProUGUI text, string key) // yazıya dil anahtarı bileşenini ekler
    {
        LocalizedLabel localized = text.gameObject.AddComponent<LocalizedLabel>();
        SerializedObject serialized = new SerializedObject(localized);
        serialized.FindProperty("label").objectReferenceValue = text;
        serialized.FindProperty("key").stringValue = key;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static TextMeshProUGUI NewText(Transform parent, string name, string content, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment) // mürekkep renginde TMP yazı kurar
    {
        GameObject created = NewUi(name, parent);
        SetRect(created.GetComponent<RectTransform>(), position, size);
        TextMeshProUGUI text = created.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = InkColor;
        return text;
    }

    private static GameObject NewUi(string name, Transform parent) // ekran arayüzü objesi oluşturur
    {
        GameObject created = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(created, name);
        created.transform.SetParent(parent, false);
        return created;
    }

    private static void SetRect(RectTransform rect, Vector2 position, Vector2 size) // merkez çapalı objenin konumunu ve boyunu ayarlar
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect) // objeyi üst objenin tamamına yayar
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}

using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class NoteUiSetup
{
    private static readonly Color PaperColor = new Color(0.9f, 0.86f, 0.73f);
    private static readonly Color InkColor = new Color(0.17f, 0.14f, 0.1f);

    public static void Run() // ekrana not kağıdı panelini ekler (yoksa) ve kapatma tuşlarını etkileşim tuşlarından alır
    {
        PlayerInteractor interactor = Object.FindAnyObjectByType<PlayerInteractor>();
        HUD hud = Object.FindAnyObjectByType<HUD>();
        Canvas canvas = hud != null ? hud.GetComponentInParent<Canvas>(true) : null;

        if (interactor == null || canvas == null || Object.FindAnyObjectByType<NotePanel>(FindObjectsInactive.Include) != null)
        {
            return;
        }

        GameObject reader = NewUi("NoteReader", canvas.transform);
        Stretch(reader.GetComponent<RectTransform>(), 0f);
        reader.transform.SetAsFirstSibling();

        GameObject paper = NewUi("Paper", reader.transform);
        RectTransform paperRect = paper.GetComponent<RectTransform>();
        paperRect.sizeDelta = new Vector2(760f, 880f);
        paperRect.localRotation = Quaternion.Euler(0f, 0f, -2f);
        paper.AddComponent<Image>().color = PaperColor;

        GameObject text = NewUi("Text", paper.transform);
        Stretch(text.GetComponent<RectTransform>(), 70f);
        TextMeshProUGUI body = text.AddComponent<TextMeshProUGUI>();
        body.fontSize = 40f;
        body.color = InkColor;
        body.alignment = TextAlignmentOptions.Center;

        NotePanel panel = reader.AddComponent<NotePanel>();
        SerializedObject serialized = new SerializedObject(panel);
        SerializedObject source = new SerializedObject(interactor);
        serialized.FindProperty("paper").objectReferenceValue = paperRect;
        serialized.FindProperty("body").objectReferenceValue = body;
        serialized.FindProperty("rightHandAction").objectReferenceValue = source.FindProperty("rightHandAction").objectReferenceValue;
        serialized.FindProperty("leftHandAction").objectReferenceValue = source.FindProperty("leftHandAction").objectReferenceValue;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject NewUi(string name, Transform parent) // ekran arayüzü objesi oluşturur
    {
        GameObject created = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(created, name);
        created.transform.SetParent(parent, false);
        return created;
    }

    private static void Stretch(RectTransform rect, float margin) // objeyi üst objenin tamamına, verilen kenar boşluğuyla yayar
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(margin, margin);
        rect.offsetMax = new Vector2(-margin, -margin);
    }
}

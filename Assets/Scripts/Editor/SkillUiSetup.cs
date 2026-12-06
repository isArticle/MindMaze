using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class SkillUiSetup
{
    private const float SideOffset = 60f;
    private const float DownOffset = 50f;
    private const float IconSize = 24f;

    public static void Run() // nişangâhın iki yanına meşale yeteneği göstergelerini kurup HUD'a bağlar
    {
        HUD hud = Object.FindAnyObjectByType<HUD>();

        if (hud == null)
        {
            return;
        }

        SerializedObject serialized = new SerializedObject(hud);
        Image circle = serialized.FindProperty("holdCircle").objectReferenceValue as Image;

        if (circle == null)
        {
            return;
        }

        EnsureIcon(serialized.FindProperty("leftSkillIcon"), "LeftSkill", circle, -SideOffset);
        EnsureIcon(serialized.FindProperty("rightSkillIcon"), "RightSkill", circle, SideOffset);
        serialized.ApplyModifiedProperties();
    }

    private static void EnsureIcon(SerializedProperty field, string name, Image template, float side) // gösterge yoksa basılı tutma çemberini kopyalayıp küçültür
    {
        if (field.objectReferenceValue != null)
        {
            return;
        }

        GameObject created = Object.Instantiate(template.gameObject, template.transform.parent);
        created.name = name;
        Undo.RegisterCreatedObjectUndo(created, name);

        Image icon = created.GetComponent<Image>();
        icon.rectTransform.anchoredPosition = template.rectTransform.anchoredPosition + new Vector2(side, -DownOffset);
        icon.rectTransform.sizeDelta = Vector2.one * IconSize;
        icon.enabled = false;
        field.objectReferenceValue = icon;
    }
}

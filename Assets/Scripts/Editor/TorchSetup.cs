using UnityEditor;
using UnityEngine;

public static class TorchSetup
{
    public static void Run() // meşale yeteneğinin ışınını oyuncu köküne değil kameraya bağlar
    {
        TorchSkill skill = Object.FindAnyObjectByType<TorchSkill>();
        Camera view = skill != null ? skill.GetComponentInChildren<Camera>() : null;

        if (view == null)
        {
            return;
        }

        SerializedObject serialized = new SerializedObject(skill);
        serialized.FindProperty("cameraTransform").objectReferenceValue = view.transform;
        serialized.ApplyModifiedProperties();
    }
}

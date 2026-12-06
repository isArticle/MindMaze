using UnityEditor;
using UnityEngine;

public static class HidingSetup
{
    public static void Run() // oyuncuya saklanma bileşenini ekleyip hareket, bakış ve gövdeye bağlar
    {
        PlayerController player = Object.FindAnyObjectByType<PlayerController>();

        if (player == null)
        {
            return;
        }

        PlayerHiding hiding = player.GetComponent<PlayerHiding>();

        if (hiding == null)
        {
            hiding = Undo.AddComponent<PlayerHiding>(player.gameObject);
        }

        SerializedObject serialized = new SerializedObject(hiding);
        serialized.FindProperty("controller").objectReferenceValue = player;
        serialized.FindProperty("look").objectReferenceValue = player.GetComponent<PlayerLook>();
        serialized.FindProperty("body").objectReferenceValue = player.GetComponent<CharacterController>();
        serialized.ApplyModifiedProperties();
    }
}

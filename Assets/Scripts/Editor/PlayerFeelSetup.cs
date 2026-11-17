using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;

public static class PlayerFeelSetup
{
    public static void Run() // kafa sallanmasını CameraPivot'a, nefesi PlayerCam'e kurar, adım seslerini sallanmaya bağlar
    {
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        Transform pivot = player != null ? player.transform.Find("CameraPivot") : null;
        Transform playerCam = pivot != null ? pivot.Find("PlayerCam") : null;

        if (playerCam == null)
        {
            return;
        }

        RemoveComponent<HeadBob>(playerCam.gameObject);

        HeadBob headBob = pivot.GetComponent<HeadBob>();

        if (headBob == null)
        {
            headBob = Undo.AddComponent<HeadBob>(pivot.gameObject);
        }

        Assign(headBob, "controller", player.GetComponent<CharacterController>());
        Assign(headBob, "bobCamera", playerCam);
        ApplyHorrorPreset(headBob);

        CameraBreathing breathing = playerCam.GetComponent<CameraBreathing>();

        if (breathing == null)
        {
            breathing = Undo.AddComponent<CameraBreathing>(playerCam.gameObject);
        }

        Assign(breathing, "controller", player.GetComponent<CharacterController>());
        Assign(breathing, "stamina", player.GetComponent<Stamina>());
        Assign(breathing, "noise", playerCam.GetComponent<CinemachineBasicMultiChannelPerlin>());

        PlayerFootsteps footsteps = player.GetComponent<PlayerFootsteps>();

        if (footsteps != null)
        {
            Assign(footsteps, "headBob", headBob);
        }
    }

    private static void ApplyHorrorPreset(HeadBob headBob) // korku oyunlarındaki gibi ince, çoğunlukla dikey sallanma değerlerini yazar
    {
        SerializedObject serialized = new SerializedObject(headBob);
        serialized.FindProperty("walkStepDistance").floatValue = 2.4f;
        serialized.FindProperty("walkBobHeight").floatValue = 0.02f;
        serialized.FindProperty("walkSwayWidth").floatValue = 0.005f;
        serialized.FindProperty("walkRoll").floatValue = 0.2f;
        serialized.FindProperty("walkLean").floatValue = 1f;
        serialized.FindProperty("walkIrregularity").floatValue = 0.05f;
        serialized.FindProperty("runStepDistance").floatValue = 2f;
        serialized.FindProperty("runBobHeight").floatValue = 0.04f;
        serialized.FindProperty("runSwayWidth").floatValue = 0.012f;
        serialized.FindProperty("runRoll").floatValue = 0.6f;
        serialized.FindProperty("runLean").floatValue = 2f;
        serialized.FindProperty("runIrregularity").floatValue = 0.2f;
        serialized.ApplyModifiedProperties();
    }

    private static void RemoveComponent<T>(GameObject target) where T : Component // bileşen varsa kaldırır
    {
        T component = target.GetComponent<T>();

        if (component != null)
        {
            Undo.DestroyObjectImmediate(component);
        }
    }

    private static void Assign(Object owner, string field, Object value) // private serialized alana referans atar
    {
        SerializedObject serialized = new SerializedObject(owner);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedProperties();
    }
}

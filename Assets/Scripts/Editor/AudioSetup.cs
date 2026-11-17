using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class AudioSetup
{
    private static readonly string[] AudioFolder = { "Assets/Audio" };
    private static readonly string[] MonoPrefixes = { "CreatureDeath", "CreatureVanish", "SealPlace" };

    public static void Run() // Assets/Audio altındaki sesleri dosya adının önekine göre ilgili alanlara bağlar
    {
        List<AudioClip> clips = LoadAllClips();
        ForceMono(clips);

        AudioManager manager = Object.FindFirstObjectByType<AudioManager>();

        if (manager != null)
        {
            EnsureStingSource(manager);
            SerializedObject serialized = new SerializedObject(manager);
            FillArray(serialized, "hurt", clips, "Hurt");
            FillArray(serialized, "pickUp", clips, "PickUp");
            FillArray(serialized, "drop", clips, "Drop");
            FillArray(serialized, "pillSwallow", clips, "Pill");
            FillArray(serialized, "torchSwing", clips, "TorchSwing");
            FillArray(serialized, "torchRelight", clips, "TorchIgnite");
            FillArray(serialized, "creatureDeath", clips, "CreatureDeath");
            FillArray(serialized, "creatureVanish", clips, "CreatureVanish");
            FillArray(serialized, "sealPlaced", clips, "SealPlace");
            FillArray(serialized, "deathSting", clips, "DeathSting");
            FillArray(serialized, "winSting", clips, "WinSting");
            serialized.ApplyModifiedProperties();

            SetSourceClip(manager.transform.Find("Ambience"), clips, "Ambience");
            SetSourceClip(manager.transform.Find("Heartbeat"), clips, "Heartbeat");
        }

        PlayerFootsteps footsteps = Object.FindFirstObjectByType<PlayerFootsteps>();

        if (footsteps != null)
        {
            SerializedObject serialized = new SerializedObject(footsteps);
            FillArray(serialized, "steps", clips, "Step");
            serialized.ApplyModifiedProperties();
        }
    }

    private static void EnsureStingSource(AudioManager manager) // ölüm/kazanma müziği için duraklatmadan etkilenmeyen ayrı 2D kaynağı kurar
    {
        Transform holder = manager.transform.Find("Stings");

        if (holder == null)
        {
            GameObject created = new GameObject("Stings");
            Undo.RegisterCreatedObjectUndo(created, "Stings");
            Undo.SetTransformParent(created.transform, manager.transform, "Stings");
            AudioSource source = created.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            holder = created.transform;
        }

        SerializedObject serialized = new SerializedObject(manager);
        serialized.FindProperty("stingSource").objectReferenceValue = holder.GetComponent<AudioSource>();
        serialized.ApplyModifiedProperties();
    }

    private static List<AudioClip> LoadAllClips() // ses klasöründeki ve alt klasörlerindeki tüm sesleri yükler
    {
        List<AudioClip> clips = new List<AudioClip>();

        foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", AudioFolder))
        {
            clips.Add(AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid)));
        }

        return clips;
    }

    private static List<AudioClip> Matching(List<AudioClip> clips, string prefix) // adı "Önek" ya da "Önek_..." olan sesleri ada göre sıralı verir
    {
        List<AudioClip> result = new List<AudioClip>();

        foreach (AudioClip clip in clips)
        {
            if (clip.name == prefix || clip.name.StartsWith(prefix + "_"))
            {
                result.Add(clip);
            }
        }

        result.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        return result;
    }

    private static void FillArray(SerializedObject serialized, string field, List<AudioClip> clips, string prefix) // eşleşen ses varsa grubun ses listesini onlarla doldurur (ses seviyesi/ton ayarına dokunmaz), yoksa elle bağlananlara dokunmaz
    {
        List<AudioClip> found = Matching(clips, prefix);

        if (found.Count == 0)
        {
            return;
        }

        SerializedProperty array = serialized.FindProperty(field + ".clips");
        array.arraySize = found.Count;

        for (int i = 0; i < found.Count; i++)
        {
            array.GetArrayElementAtIndex(i).objectReferenceValue = found[i];
        }
    }

    private static void SetSourceClip(Transform holder, List<AudioClip> clips, string prefix) // loop çalan kaynağa (ambiyans, kalp) eşleşen ilk sesi koyar
    {
        List<AudioClip> found = Matching(clips, prefix);

        if (holder == null || found.Count == 0)
        {
            return;
        }

        AudioSource source = holder.GetComponent<AudioSource>();
        Undo.RecordObject(source, "Set Clip");
        source.clip = found[0];
    }

    private static void ForceMono(List<AudioClip> clips) // dünyada 3D çalan sesleri mono yapar ki yönü doğru duyulsun
    {
        foreach (string prefix in MonoPrefixes)
        {
            foreach (AudioClip clip in Matching(clips, prefix))
            {
                AudioImporter importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));

                if (!importer.forceToMono)
                {
                    importer.forceToMono = true;
                    importer.SaveAndReimport();
                }
            }
        }
    }
}

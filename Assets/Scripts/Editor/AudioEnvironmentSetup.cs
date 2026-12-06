using UnityEditor;
using UnityEngine;

public static class AudioEnvironmentSetup
{
    private const string CreaturePath = "Assets/Prefabs/Creature.prefab";

    public static void Run() // labirente yankı (reverb) bölgesi koyar; yaratık ve oda uğultusu gibi sürekli sesli kaynaklara duvar kapanması bileşenini ekler
    {
        BuildReverbZone();
        EditCreaturePrefab();
        GameObject rooms = GameObject.Find("PuzzleRooms");

        if (rooms == null)
        {
            return;
        }

        foreach (AudioSource beacon in rooms.GetComponentsInChildren<AudioSource>(true))
        {
            AddOcclusion(beacon.gameObject, beacon);
        }
    }

    private static void BuildReverbZone() // tüm labirenti kaplayan koridor yankısı bölgesini kurar (dinleyici içindeyken tüm 3D sesler yankılanır)
    {
        GameObject environment = GameObject.Find("Environment");

        if (environment == null || environment.transform.Find("ReverbZone") != null)
        {
            return;
        }

        GameObject holder = new GameObject("ReverbZone");
        Undo.RegisterCreatedObjectUndo(holder, "ReverbZone");
        holder.transform.SetParent(environment.transform, false);
        holder.transform.position = new Vector3(0f, 2f, 0f);

        AudioReverbZone zone = holder.AddComponent<AudioReverbZone>();
        zone.reverbPreset = AudioReverbPreset.StoneCorridor;
        zone.minDistance = 115f;
        zone.maxDistance = 130f;
    }

    private static void EditCreaturePrefab() // yaratığın ayak ve ses kaynaklarına duvar kapanmasını ekler
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(CreaturePrefab());
        CreatureAudio audio = contents.GetComponentInChildren<CreatureAudio>();

        if (audio != null)
        {
            SerializedObject serialized = new SerializedObject(audio);

            foreach (string field in new[] { "footstepSource", "voiceSource" })
            {
                AudioSource source = serialized.FindProperty(field).objectReferenceValue as AudioSource;

                if (source != null)
                {
                    AddOcclusion(source.gameObject, source);
                }
            }

            PrefabUtility.SaveAsPrefabAsset(contents, CreaturePrefab());
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static string CreaturePrefab() // yaratık prefab yolunu verir
    {
        return CreaturePath;
    }

    private static void AddOcclusion(GameObject target, AudioSource source) // kaynağın objesine alçak geçiren filtre ve kapanma bileşenini (yoksa) ekler
    {
        if (target.GetComponent<AudioOcclusion>() != null)
        {
            return;
        }

        AudioLowPassFilter filter = target.GetComponent<AudioLowPassFilter>() != null ? target.GetComponent<AudioLowPassFilter>() : target.AddComponent<AudioLowPassFilter>();
        AudioOcclusion occlusion = target.AddComponent<AudioOcclusion>();
        SerializedObject serialized = new SerializedObject(occlusion);
        serialized.FindProperty("source").objectReferenceValue = source;
        serialized.FindProperty("lowPass").objectReferenceValue = filter;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}

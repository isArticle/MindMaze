using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AssetHub))]
public class AssetHubEditor : Editor
{
    private static readonly Color EmptyColor = new Color(1f, 0.85f, 0.3f);

    private List<ModelSlot> slots;
    private List<MonoBehaviour> soundOwners;
    private List<AudioSource> loopSources;

    private void OnEnable() // obje seçilince listeleri toplar
    {
        Refresh();
    }

    private void Refresh() // model yuvalarını, ses gruplarını ve loop kaynaklarını yeniden bulur
    {
        slots = AssetHubScanner.Find<ModelSlot>();
        soundOwners = AssetHubScanner.FindSoundOwners();
        loopSources = AssetHubScanner.FindLoopSources();
    }

    public override void OnInspectorGUI() // tüm modelleri ve sesleri tek yerde sürükle-bırak alanı olarak çizer; boşlar sarı görünür
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorGUILayout.HelpBox("Play modundayken değişiklik kalıcı olmaz. Play'den çıkınca kullan.", MessageType.Warning);
            return;
        }

        EditorGUILayout.HelpBox("Model ya da sesi alana sürükle; ilgili prefab/yöneticiye doğrudan yazılır. Sarı = boş (greybox ya da sessiz).", MessageType.Info);

        if (GUILayout.Button("Listeyi yenile"))
        {
            Refresh();
        }

        Header("Modeller");
        slots.RemoveAll(slot => slot == null);

        foreach (ModelSlot slot in slots)
        {
            ModelSlotGUI.Draw(slot, AssetHubScanner.Label(slot));
        }

        Header("Loop sesleri");
        loopSources.RemoveAll(source => source == null);

        foreach (AudioSource source in loopSources)
        {
            DrawLoopSource(source);
        }

        Header("Ses grupları");
        soundOwners.RemoveAll(owner => owner == null);

        foreach (MonoBehaviour owner in soundOwners)
        {
            DrawSoundOwner(owner);
        }
    }

    private void DrawLoopSource(AudioSource source) // loop kaynağının sesini tek alandan değiştirir
    {
        Color previous = GUI.color;
        GUI.color = source.clip == null ? EmptyColor : previous;
        AudioClip clip = (AudioClip)EditorGUILayout.ObjectField(AssetHubScanner.Label(source), source.clip, typeof(AudioClip), false);
        GUI.color = previous;

        if (clip != source.clip)
        {
            Undo.RecordObject(source, "Loop sesi");
            source.clip = clip;
            Save(source);
        }
    }

    private void DrawSoundOwner(MonoBehaviour owner) // bileşenin her ses grubunu (ses listesi + ses seviyesi + ton farkı) çizer
    {
        SerializedObject serialized = new SerializedObject(owner);
        EditorGUILayout.LabelField($"{AssetHubScanner.Label(owner)} ({owner.GetType().Name})", EditorStyles.miniBoldLabel);
        EditorGUI.indentLevel++;

        foreach (SerializedProperty group in AssetHubScanner.SoundGroups(serialized))
        {
            Color previous = GUI.color;
            GUI.color = group.FindPropertyRelative("clips").arraySize == 0 ? EmptyColor : previous;
            EditorGUILayout.PropertyField(group, true);
            GUI.color = previous;
        }

        EditorGUI.indentLevel--;

        if (serialized.ApplyModifiedProperties())
        {
            Save(owner);
        }
    }

    private static void Header(string title) // bölüm başlığı
    {
        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
    }

    private static void Save(Component changed) // prefab dosyasındaysa dosyayı kaydeder, sahnedeyse sahneyi değişmiş işaretler
    {
        EditorUtility.SetDirty(changed);

        if (EditorUtility.IsPersistent(changed))
        {
            AssetDatabase.SaveAssetIfDirty(changed);
        }
    }
}

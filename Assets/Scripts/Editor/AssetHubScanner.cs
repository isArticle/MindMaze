using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class AssetHubScanner
{
    private const string PrefabFolder = "Assets/Prefabs";
    private const string SoundGroupType = "SoundGroup";

    public static List<T> Find<T>() where T : Component // Prefabs klasöründeki prefablarda ve sahnede (o prefabların kopyaları hariç) bu bileşenleri bulur
    {
        List<T> found = new List<T>();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder }))
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            found.AddRange(prefab.GetComponentsInChildren<T>(true));
        }

        foreach (T component in Object.FindObjectsByType<T>(FindObjectsInactive.Include))
        {
            if (!IsCopyOfListedPrefab(component))
            {
                found.Add(component);
            }
        }

        return found;
    }

    public static List<MonoBehaviour> FindSoundOwners() // en az bir ses grubu (SoundGroup) alanı olan bileşenleri bulur
    {
        List<MonoBehaviour> owners = new List<MonoBehaviour>();

        foreach (MonoBehaviour behaviour in Find<MonoBehaviour>())
        {
            if (behaviour != null && SoundGroups(new SerializedObject(behaviour)).Count > 0)
            {
                owners.Add(behaviour);
            }
        }

        return owners;
    }

    public static List<AudioSource> FindLoopSources() // loop çalan ses kaynaklarını (ambiyans, kalp atışı, yaratık adımı gibi) bulur
    {
        return Find<AudioSource>().FindAll(source => source.loop);
    }

    public static List<SerializedProperty> SoundGroups(SerializedObject serialized) // bileşendeki üst seviye SoundGroup alanlarını verir
    {
        List<SerializedProperty> groups = new List<SerializedProperty>();
        SerializedProperty iterator = serialized.GetIterator();
        bool enterChildren = true;

        while (iterator.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (IsSoundGroup(iterator))
            {
                groups.Add(iterator.Copy());
            }
        }

        return groups;
    }

    private static bool IsSoundGroup(SerializedProperty property) // alan SoundGroup mu (tür adı ya da içindeki ses listesi + ses seviyesi + ton farkı alanlarından anlaşılır)
    {
        if (property.type == SoundGroupType)
        {
            return true;
        }

        return property.propertyType == SerializedPropertyType.Generic
            && property.FindPropertyRelative("clips") != null
            && property.FindPropertyRelative("volume") != null
            && property.FindPropertyRelative("pitchVariation") != null;
    }

    public static string Label(Component component) // listede görünecek ad: prefab adı ya da sahnedeki yolu
    {
        if (EditorUtility.IsPersistent(component))
        {
            string prefab = component.transform.root.name;
            return component.transform == component.transform.root ? prefab : $"{prefab}/{component.name}";
        }

        Transform parent = component.transform.parent;
        return parent != null ? $"{parent.name}/{component.name}" : component.name;
    }

    private static bool IsCopyOfListedPrefab(Component component) // sahnedeki obje, listede zaten olan bir prefabın kopyası mı
    {
        if (!PrefabUtility.IsPartOfPrefabInstance(component))
        {
            return false;
        }

        string sourcePath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(component);
        return sourcePath.StartsWith(PrefabFolder);
    }
}

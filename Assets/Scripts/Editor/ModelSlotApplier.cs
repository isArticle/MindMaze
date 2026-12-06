using UnityEditor;
using UnityEngine;

public static class ModelSlotApplier
{
    private const string InstanceName = "Model";

    public static bool IsValidModel(GameObject candidate) // boş, ya da proje içindeki bir model/prefab dosyası olmalı; sahne objesi ve kendi yuvalı prefablarımız kabul edilmez
    {
        if (candidate == null)
        {
            return true;
        }

        return EditorUtility.IsPersistent(candidate) && candidate.GetComponentInChildren<ModelSlot>(true) == null;
    }

    public static void Apply(ModelSlot slot) // yuvanın modelini yeniden kurar: prefab dosyasındaysa dosyayı açıp kaydeder, sahnedeyse yerinde kurar
    {
        if (slot == null)
        {
            return;
        }

        if (EditorUtility.IsPersistent(slot))
        {
            AssetDatabase.SaveAssetIfDirty(slot);
            ApplyToAsset(AssetDatabase.GetAssetPath(slot));
            return;
        }

        Undo.RegisterFullObjectHierarchyUndo(slot.gameObject, "Model");
        Rebuild(slot);
        EditorUtility.SetDirty(slot.gameObject);
    }

    private static void ApplyToAsset(string path) // prefab dosyasını açar, modeli kurar, kaydeder
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(path);
        Rebuild(contents.GetComponent<ModelSlot>());
        PrefabUtility.SaveAsPrefabAsset(contents, path);
        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void Rebuild(ModelSlot slot) // eski modeli siler; model varsa yenisini kopyalayıp yerleştirir ve greybox'ı gizler, yoksa greybox'ı geri açar
    {
        RemoveOldInstance(slot);
        bool hasModel = slot.Model != null;
        SetGreyboxVisible(slot, !hasModel);
        Transform instance = null;

        if (hasModel)
        {
            instance = Object.Instantiate(slot.Model, slot.transform).transform;
            instance.name = InstanceName;
            ModelSanitizer.Clean(instance.gameObject);
            ModelSanitizer.CopyLook(slot, instance.gameObject);
            ModelPlacement.Place(slot, instance);
        }

        SerializedObject serialized = new SerializedObject(slot);
        serialized.FindProperty("modelInstance").objectReferenceValue = instance;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void RemoveOldInstance(ModelSlot slot) // önceki modeli (kayıtlı referans ya da "Model" adlı çocuk) siler
    {
        Transform old = slot.ModelInstance != null ? slot.ModelInstance : slot.transform.Find(InstanceName);

        if (old != null)
        {
            Object.DestroyImmediate(old.gameObject);
        }
    }

    private static void SetGreyboxVisible(ModelSlot slot, bool visible) // greybox parçalarını açar ya da gizler
    {
        if (slot.GreyboxRenderers == null)
        {
            return;
        }

        foreach (Renderer renderer in slot.GreyboxRenderers)
        {
            if (renderer != null)
            {
                renderer.enabled = visible;
            }
        }
    }
}

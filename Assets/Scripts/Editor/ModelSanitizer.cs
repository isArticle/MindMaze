using UnityEditor;
using UnityEngine;

public static class ModelSanitizer
{
    private const int CleanPasses = 3;

    public static void Clean(GameObject model) // modelden görüntü dışındaki her şeyi (collider, script, rigidbody, ses, ışık, kamera) siler; oyunun kendi bileşenleri kökte kalır
    {
        foreach (Transform part in model.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(part.gameObject);
        }

        for (int pass = 0; pass < CleanPasses; pass++)
        {
            foreach (Component component in model.GetComponentsInChildren<Component>(true))
            {
                if (component != null && !IsVisual(component))
                {
                    Object.DestroyImmediate(component);
                }
            }
        }

        foreach (Animator animator in model.GetComponentsInChildren<Animator>(true))
        {
            animator.applyRootMotion = false;
        }
    }

    public static void CopyLook(ModelSlot slot, GameObject model) // greybox'ın layer, gölge ve rendering layer ayarlarını modele aktarır (el ışığı gibi sistemler bozulmasın)
    {
        Renderer reference = FirstGreybox(slot);

        foreach (Transform child in model.GetComponentsInChildren<Transform>(true))
        {
            child.gameObject.layer = slot.gameObject.layer;
        }

        if (reference == null)
        {
            return;
        }

        foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
        {
            renderer.shadowCastingMode = reference.shadowCastingMode;
            renderer.renderingLayerMask = reference.renderingLayerMask;
        }
    }

    private static bool IsVisual(Component component) // görüntüye ait bileşen mi (bunlar modelde kalır)
    {
        return component is Transform
            || component is MeshFilter
            || component is Renderer
            || component is Animator
            || component is LODGroup
            || component is ParticleSystem;
    }

    private static Renderer FirstGreybox(ModelSlot slot) // ayarları kopyalanacak ilk greybox parçasını verir
    {
        if (slot.GreyboxRenderers == null)
        {
            return null;
        }

        foreach (Renderer renderer in slot.GreyboxRenderers)
        {
            if (renderer != null)
            {
                return renderer;
            }
        }

        return null;
    }
}

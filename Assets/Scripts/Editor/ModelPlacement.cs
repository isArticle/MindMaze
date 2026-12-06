using UnityEngine;

public static class ModelPlacement
{
    private const float MinSize = 0.0001f;

    public static void Place(ModelSlot slot, Transform model) // modeli döndürür, istenirse greybox boyuna sığdırıp tabanını hizalar, sonra elle verilen kaydırmayı ekler
    {
        model.localRotation = Quaternion.Euler(slot.Rotation);
        model.localPosition = Vector3.zero;
        model.localScale = Vector3.one;

        bool hasTarget = TryGetBounds(slot.GreyboxRenderers, out Bounds target);
        bool hasModel = TryGetBounds(model.GetComponentsInChildren<Renderer>(true), out Bounds current);

        if (slot.AutoFit && hasTarget && hasModel && current.size.y > MinSize)
        {
            model.localScale = Vector3.one * (target.size.y / current.size.y * slot.Scale);
            TryGetBounds(model.GetComponentsInChildren<Renderer>(true), out Bounds fitted);
            Vector3 shift = new Vector3(target.center.x - fitted.center.x, target.min.y - fitted.min.y, target.center.z - fitted.center.z);
            model.position += shift;
        }
        else
        {
            model.localScale = Vector3.one * slot.Scale;
        }

        model.localPosition += slot.Offset;
    }

    private static bool TryGetBounds(Renderer[] renderers, out Bounds bounds) // renderer'ların mesh'lerinden (gizli olsalar bile) dünya sınırlarını hesaplar
    {
        bounds = new Bounds();
        bool found = false;

        if (renderers == null)
        {
            return false;
        }

        foreach (Renderer renderer in renderers)
        {
            Mesh mesh = MeshOf(renderer);

            if (mesh == null)
            {
                continue;
            }

            Bounds world = ToWorld(mesh.bounds, renderer.transform);

            if (found)
            {
                bounds.Encapsulate(world);
            }
            else
            {
                bounds = world;
                found = true;
            }
        }

        return found;
    }

    private static Mesh MeshOf(Renderer renderer) // renderer'ın kullandığı mesh'i verir (normal ya da iskeletli)
    {
        if (renderer is SkinnedMeshRenderer skinned)
        {
            return skinned.sharedMesh;
        }

        if (renderer != null && renderer.TryGetComponent(out MeshFilter filter))
        {
            return filter.sharedMesh;
        }

        return null;
    }

    private static Bounds ToWorld(Bounds local, Transform space) // yerel kutunun 8 köşesini dünyaya çevirip saran kutuyu verir
    {
        Bounds result = new Bounds(space.TransformPoint(local.center), Vector3.zero);

        for (int corner = 0; corner < 8; corner++)
        {
            Vector3 sign = new Vector3((corner & 1) == 0 ? -1f : 1f, (corner & 2) == 0 ? -1f : 1f, (corner & 4) == 0 ? -1f : 1f);
            result.Encapsulate(space.TransformPoint(local.center + Vector3.Scale(local.extents, sign)));
        }

        return result;
    }
}

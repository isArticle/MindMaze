using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public static class MazeParts
{
    private const float BarThickness = 0.12f;
    private const float BarSpacing = 0.4f;
    private const string RewardIcon = "sv_label_3";

    public static GameObject Box(string name, Transform parent, Vector3 center, Vector3 size, Material material) // verilen merkez ve boyutta küp oluşturur
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.isStatic = true;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = center;
        box.transform.localScale = size;

        if (material != null)
        {
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        return box;
    }

    public static void Solid(string name, Transform parent, Vector3 ground, Vector3 cell, float bottom, float top, Material material) // zemindeki noktanın üstünde, iki yükseklik arasını dolduran ve üstünde yürünmeyen blok kurar
    {
        Vector3 center = ground + Vector3.up * ((bottom + top) / 2f);
        Vector3 size = new Vector3(cell.x, top - bottom, cell.z);
        MakeNotWalkable(Box(name, parent, center, size, material));
    }

    public static void Narrow(Transform parent, Vector3 ground, Vector3 cell, bool corridorAlongZ, float gap, float height, Material material) // koridorun iki yanını doldurup ortada dar bir geçit bırakır
    {
        Vector3 across = corridorAlongZ ? Vector3.right : Vector3.forward;
        float full = corridorAlongZ ? cell.x : cell.z;
        float strip = (full - gap) / 2f;
        Vector3 stripSize = corridorAlongZ ? new Vector3(strip, 0f, cell.z) : new Vector3(cell.x, 0f, strip);
        Vector3 shift = across * ((full - strip) / 2f);

        Solid("Narrow", parent, ground - shift, stripSize, 0f, height, material);
        Solid("Narrow", parent, ground + shift, stripSize, 0f, height, material);
    }

    public static void Bars(Transform parent, Vector3 ground, Vector3 cell, bool passageAlongZ, float opening, float height, Material wall, Material bar) // duvar karesine arkası görünen ama geçilemeyen parmaklık, üstüne duvar kurar
    {
        Vector3 line = passageAlongZ ? Vector3.right : Vector3.forward;
        float length = passageAlongZ ? cell.x : cell.z;
        int count = Mathf.FloorToInt(length / BarSpacing);
        Vector3 barSize = new Vector3(BarThickness, 0f, BarThickness);

        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) / 2f) * BarSpacing;
            Solid("Bar", parent, ground + line * offset, barSize, 0f, opening, bar);
        }

        Solid("BarTop", parent, ground, cell, opening, height, wall);
    }

    public static void Reward(Transform parent, Vector3 ground) // ödül konacak çıkmaz sokağı sahnede etiketli boş objeyle işaretler
    {
        GameObject spot = new GameObject("RewardSpot");
        spot.transform.SetParent(parent, false);
        spot.transform.localPosition = ground;
        Texture2D icon = EditorGUIUtility.IconContent(RewardIcon).image as Texture2D;
        EditorGUIUtility.SetIconForObject(spot, icon);
    }

    public static void Panel(string name, Transform parent, Vector3 center, Vector3 size, Material material) // prefab görünüşü için collider'sız, statik olmayan küp oluşturur
    {
        GameObject panel = Box(name, parent, center, size, material);
        panel.isStatic = false;
        Object.DestroyImmediate(panel.GetComponent<Collider>());
    }

    public static Material LitMaterial(string path, Color color) // düz renkli URP materyalini verir, yoksa oluşturur
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(material, path);
        }

        return material;
    }

    private static void MakeNotWalkable(GameObject part) // parçanın tepesini NavMesh'ten çıkarır
    {
        NavMeshModifier modifier = part.AddComponent<NavMeshModifier>();
        modifier.overrideArea = true;
        modifier.area = NavMesh.GetAreaFromName("Not Walkable");
    }
}

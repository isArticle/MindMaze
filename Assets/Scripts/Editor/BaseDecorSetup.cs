using UnityEditor;
using UnityEngine;

public static class BaseDecorSetup
{
    private const string MaterialFolder = "Assets/Materials/";
    private const string LayoutMarker = "Layout_v2";
    private const float SpawnDistance = 4.2f;

    public static void Run() // base'i düzenli bir kamp yerine çevirir: ateşin çevresinde üç kütük, batıda iki çadır, güneydoğuda masa ve erzak; oyuncuyu ateşin güneyine, ateşe bakar şekilde koyar
    {
        GameObject environment = GameObject.Find("Environment");
        BaseLight campfire = Object.FindAnyObjectByType<BaseLight>();
        PlayerController player = Object.FindAnyObjectByType<PlayerController>();

        if (environment == null || campfire == null)
        {
            return;
        }

        Transform old = environment.transform.Find("BaseDecor");

        if (old != null && old.Find(LayoutMarker) != null)
        {
            return;
        }

        if (old != null)
        {
            Undo.DestroyObjectImmediate(old.gameObject);
        }

        Transform root = PuzzleParts.Group(environment.transform, "BaseDecor");
        PuzzleParts.Group(root, LayoutMarker);
        Vector3 fire = new Vector3(campfire.transform.position.x, 0f, campfire.transform.position.z);

        BuildFireLogs(root, fire);
        BuildTent(root, new Vector3(-8f, 0f, 5.5f));
        BuildTent(root, new Vector3(-8f, 0f, -5.5f));
        BuildBackpack(root, new Vector3(-5.3f, 0f, 5.2f), new Color(0.15f, 0.25f, 0.5f));
        BuildBackpack(root, new Vector3(-5.3f, 0f, -5.8f), new Color(0.55f, 0.2f, 0.15f));
        BuildTable(root, new Vector3(8.5f, 0f, -9f));
        BuildSupplies(root);

        if (player != null)
        {
            Undo.RecordObject(player.transform, "Spawn");
            player.transform.SetPositionAndRotation(fire + new Vector3(0f, 1f, -SpawnDistance), Quaternion.identity);
        }
    }

    private static Material Mat(string name, Color color) // düz renkli materyal verir
    {
        return MazeParts.LitMaterial(MaterialFolder + "Decor2_" + name + ".mat", color);
    }

    private static GameObject Part(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool keepCollider) // süs parçası kurar, istenmezse collider'ını siler
    {
        GameObject part = PuzzleParts.Part(type, name, parent, position, scale, material);

        if (!keepCollider)
        {
            PuzzleParts.RemoveCollider(part);
        }

        return part;
    }

    private static void BuildFireLogs(Transform root, Vector3 fire) // ateşin batı, doğu ve kuzeyine birer yatık kütük koyar; güney tarafı oyuncu için açık kalır
    {
        Material wood = Mat("Wood", new Color(0.45f, 0.3f, 0.18f));
        Vector3 size = new Vector3(0.45f, 0.9f, 0.45f);
        Part(PrimitiveType.Cylinder, "LogWest", root, fire + new Vector3(-2.3f, 0.225f, 0f), size, wood, true).transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Part(PrimitiveType.Cylinder, "LogEast", root, fire + new Vector3(2.3f, 0.225f, 0f), size, wood, true).transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Part(PrimitiveType.Cylinder, "LogNorth", root, fire + new Vector3(0f, 0.225f, 2.3f), size, wood, true).transform.rotation = Quaternion.Euler(0f, 0f, 90f);
    }

    private static void BuildTent(Transform root, Vector3 center) // iki eğik panelden "/\" biçimli çadır kurar; girişi doğuya (ateşe) bakar
    {
        Transform tent = PuzzleParts.Group(root, "Tent");
        tent.SetPositionAndRotation(center, Quaternion.Euler(0f, 90f, 0f));
        Material fabric = Mat("Tent", new Color(0.25f, 0.4f, 0.28f));
        Vector3 panel = new Vector3(2.1f, 0.05f, 3.2f);
        Part(PrimitiveType.Cube, "PanelLeft", tent, new Vector3(-0.6f, 0.85f, 0f), panel, fabric, false).transform.localRotation = Quaternion.Euler(0f, 0f, 55f);
        Part(PrimitiveType.Cube, "PanelRight", tent, new Vector3(0.6f, 0.85f, 0f), panel, fabric, false).transform.localRotation = Quaternion.Euler(0f, 0f, -55f);

        BoxCollider body = tent.gameObject.AddComponent<BoxCollider>();
        body.center = new Vector3(0f, 0.85f, 0f);
        body.size = new Vector3(2.4f, 1.7f, 3.2f);
    }

    private static void BuildBackpack(Transform root, Vector3 position, Color color) // çadırın önüne sırt çantası koyar
    {
        Part(PrimitiveType.Cube, "Backpack", root, position + Vector3.up * 0.3f, new Vector3(0.45f, 0.6f, 0.3f), Mat("Backpack" + color.r, color), true);
    }

    private static void BuildTable(Transform root, Vector3 center) // masa, iki bank, üstünde fener ve çizim defteri kurar
    {
        Transform table = PuzzleParts.Group(root, "Table");
        table.position = center;
        Material wood = Mat("Wood", new Color(0.45f, 0.3f, 0.18f));
        Part(PrimitiveType.Cube, "Top", table, new Vector3(0f, 0.75f, 0f), new Vector3(2f, 0.08f, 0.9f), wood, true);

        foreach (float x in new[] { -0.9f, 0.9f })
        {
            foreach (float z in new[] { -0.35f, 0.35f })
            {
                Part(PrimitiveType.Cube, "Leg", table, new Vector3(x, 0.37f, z), new Vector3(0.08f, 0.74f, 0.08f), wood, true);
            }
        }

        Part(PrimitiveType.Cube, "BenchNear", table, new Vector3(0f, 0.25f, -0.85f), new Vector3(1.9f, 0.08f, 0.32f), wood, true);
        Part(PrimitiveType.Cube, "BenchFar", table, new Vector3(0f, 0.25f, 0.85f), new Vector3(1.9f, 0.08f, 0.32f), wood, true);
        Part(PrimitiveType.Sphere, "Lantern", table, new Vector3(-0.5f, 0.9f, 0f), Vector3.one * 0.22f, PuzzleParts.Glow("Decor2_Lantern", new Color(1f, 0.8f, 0.45f)), false);
        Part(PrimitiveType.Cube, "SketchPad", table, new Vector3(0.45f, 0.8f, 0f), new Vector3(0.4f, 0.02f, 0.3f), Mat("Paper", new Color(0.92f, 0.88f, 0.74f)), false);
    }

    private static void BuildSupplies(Transform root) // masanın yanına soğutucu kutu ve sandık, güneye odun yığını koyar
    {
        Part(PrimitiveType.Cube, "Cooler", root, new Vector3(11.2f, 0.25f, -10.8f), new Vector3(0.9f, 0.5f, 0.55f), Mat("Cooler", new Color(0.7f, 0.2f, 0.2f)), true);
        Part(PrimitiveType.Cube, "Crate", root, new Vector3(11.2f, 0.3f, -9.6f), Vector3.one * 0.6f, Mat("Crate", new Color(0.55f, 0.4f, 0.22f)), true);

        Material wood = Mat("Wood", new Color(0.45f, 0.3f, 0.18f));
        Vector3 size = new Vector3(0.22f, 0.6f, 0.22f);
        Vector3 pile = new Vector3(-5f, 0f, -11.8f);

        for (int i = 0; i < 3; i++)
        {
            Part(PrimitiveType.Cylinder, "Firewood", root, pile + new Vector3(0f, 0.11f, (i - 1) * 0.24f), size, wood, false).transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        }

        for (int i = 0; i < 2; i++)
        {
            Part(PrimitiveType.Cylinder, "Firewood", root, pile + new Vector3(0f, 0.31f, (i - 0.5f) * 0.24f), size, wood, false).transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        }
    }
}

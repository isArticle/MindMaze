using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class AtmosphereSetup
{
    private static readonly Color MoonColor = new Color(0.55f, 0.65f, 1f);
    private const float MoonIntensity = 0.08f;
    private const uint HandsLayer = 1u << 1;
    private static readonly Vector3 HandLightOffset = new Vector3(0f, -0.15f, 0.25f);

    public static void Run(Scene scene) // ay ışığını ve el ışığını kurar; varsa dokunmaz
    {
        CreateMoonlight(scene);
        CreateHandLight();
        LimitHandLightToHands();
        AddHeldPrefabsToHandsLayer();
    }

    private static void LimitHandLightToHands() // el ışığı sadece Hands rendering layer'ındaki objeleri aydınlatır (URP bunu UniversalAdditionalLightData'dan okur), duvarları etkilemez
    {
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        Transform handLight = player != null ? player.transform.Find("CameraPivot/HandLight") : null;

        if (handLight == null)
        {
            return;
        }

        Light light = handLight.GetComponent<Light>();
        Undo.RecordObject(light, "Hand Light Layer");
        light.renderingLayerMask = (int)HandsLayer;

        UniversalAdditionalLightData urpData = light.GetComponent<UniversalAdditionalLightData>();

        if (urpData == null)
        {
            urpData = Undo.AddComponent<UniversalAdditionalLightData>(handLight.gameObject);
        }

        SerializedObject serialized = new SerializedObject(urpData);
        serialized.FindProperty("m_RenderingLayersMask.m_Bits").longValue = HandsLayer;
        serialized.FindProperty("m_RenderingLayers").longValue = HandsLayer;
        serialized.ApplyModifiedProperties();
    }

    private static void AddHeldPrefabsToHandsLayer() // tüm eşyaların elde modellerini Default'a ek olarak Hands layer'ına koyar
    {
        foreach (string guid in AssetDatabase.FindAssets("t:ItemData"))
        {
            ItemData item = AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(guid));

            if (item == null || item.HeldPrefab == null)
            {
                continue;
            }

            string path = AssetDatabase.GetAssetPath(item.HeldPrefab);
            GameObject contents = PrefabUtility.LoadPrefabContents(path);

            foreach (Renderer renderer in contents.GetComponentsInChildren<Renderer>(true))
            {
                renderer.renderingLayerMask |= HandsLayer;
            }

            PrefabUtility.SaveAsPrefabAsset(contents, path);
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }

    private static void CreateHandLight() // kamera pivotuna sadece elleri aydınlatan kısa menzilli, gölgesiz ışık ekler
    {
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        Transform pivot = player != null ? player.transform.Find("CameraPivot") : null;

        if (pivot == null || pivot.Find("HandLight") != null)
        {
            return;
        }

        GameObject handLight = new GameObject("HandLight");
        Undo.RegisterCreatedObjectUndo(handLight, "Hand Light");
        handLight.transform.SetParent(pivot, false);
        handLight.transform.localPosition = HandLightOffset;

        Light light = handLight.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = MoonColor;
        light.intensity = 0.6f;
        light.range = 1.5f;
        light.shadows = LightShadows.None;
    }

    private static void CreateMoonlight(Scene scene) // Environment/Lighting altına sönük, gölgesiz ay ışığını kurar
    {
        Transform lighting = FindLighting(scene);

        if (lighting == null || lighting.Find("Moonlight") != null)
        {
            return;
        }

        GameObject moon = new GameObject("Moonlight");
        Undo.RegisterCreatedObjectUndo(moon, "Moonlight");
        moon.transform.SetParent(lighting, false);
        moon.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        Light light = moon.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = MoonColor;
        light.intensity = MoonIntensity;
        light.shadows = LightShadows.None;
    }

    private static Transform FindLighting(Scene scene) // Environment/Lighting grubunu bulur
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "Environment")
            {
                return root.transform.Find("Lighting");
            }
        }

        return null;
    }
}

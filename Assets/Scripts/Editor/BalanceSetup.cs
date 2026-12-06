using UnityEditor;
using UnityEngine;

public static class BalanceSetup
{
    private const string CompassHeldPath = "Assets/Prefabs/Compass_Held.prefab";
    private const string PhantomPath = "Assets/Prefabs/Phantom.prefab";
    private const string TorchHeldPath = "Assets/Prefabs/Torch_Held.prefab";
    private const float TorchLightIntensity = 5f;
    private const float TorchLightRange = 6.5f;

    public static void Run() // akıl sağlığı aşamalarına göre (100-70 normal, 70-40 halüsinasyon, 40-0 tehlike) tüm değerleri yazar
    {
        ApplyCreatureTiers();
        Apply<HallucinationSounds>(("startSanity", 70f), ("calmInterval", 18f), ("panicInterval", 6f));
        Apply<PhantomSpawner>(
            ("stopSanity", 40f), ("startSanity", 85f), ("glimpseStopSanity", 70f), ("minGlimpseInterval", 15f), ("maxGlimpseInterval", 25f),
            ("jumpscareStartSanity", 70f), ("minJumpscareCooldown", 60f), ("maxJumpscareCooldown", 90f), ("minFirstJumpscareDelay", 12f), ("maxFirstJumpscareDelay", 22f),
            ("minDistance", 4f), ("maxDistance", 14f), ("minSideAngle", 10f), ("maxSideAngle", 25f));
        ApplyToPrefab<PhantomCreature>(PhantomPath, ("lookAngle", 7f), ("lifetime", 2.5f), ("heightOffset", 1f));
        Apply<SanityCameraEffects>(
            ("driftStartSanity", 70f), ("maxDrift", 2f), ("driftSpeed", 0.1f),
            ("tremorStartSanity", 40f), ("maxTremor", 0.3f),
            ("pulseStartSanity", 25f), ("maxPulseFov", 2.5f));
        Apply<AudioManager>(("heartbeatStartSanity", 85f));
        Apply<SanitySystem>(("drainPerSecond", 1f), ("jumpscareLoss", 5f), ("sealDrainMultiplier", 2f));
        WireSanityHands();
        ApplyToPrefab<Torch>(TorchHeldPath, ("radius", 2.5f));
        ApplyTorchLight();
        DisableBehindJumpscare();
        Apply<Hands>(("tossSpeed", 1.2f), ("tossLift", 0.8f));
        ApplyToPrefab<Compass>(CompassHeldPath, ("jitterBelow", 0.6f), ("maxJitter", 25f), ("confuseBelow", 0.15f));
    }

    private static void ApplyTorchLight() // elde tutulan meşalenin ışığını kısar (oynanış yarıçapı ayrı, bu sadece görsel parlaklık)
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(TorchHeldPath);
        Light light = contents.GetComponentInChildren<Light>();

        if (light != null)
        {
            light.intensity = TorchLightIntensity;
            light.range = TorchLightRange;
            PrefabUtility.SaveAsPrefabAsset(contents, TorchHeldPath);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void DisableBehindJumpscare() // arkadan pusu kameraya girmediği için kapatır; önden ve köşeden jumpscare kalır
    {
        PhantomSpawner spawner = Object.FindAnyObjectByType<PhantomSpawner>();

        if (spawner != null)
        {
            SerializedObject serialized = new SerializedObject(spawner);
            serialized.FindProperty("behind.enabled").boolValue = false;
            serialized.ApplyModifiedProperties();
        }
    }

    private static void WireSanityHands() // SanitySystem'in eller referansını oyuncunun Hands bileşenine bağlar
    {
        SanitySystem sanity = Object.FindAnyObjectByType<SanitySystem>();
        Hands hands = Object.FindAnyObjectByType<Hands>();

        if (sanity == null || hands == null)
        {
            return;
        }

        SerializedObject serialized = new SerializedObject(sanity);
        serialized.FindProperty("hands").objectReferenceValue = hands;
        serialized.ApplyModifiedProperties();
    }

    private static void ApplyCreatureTiers() // gerçek yaratıklar ancak 40'ın altında doğar; hızlar yürümeden (3.5) fazla
    {
        CreatureSpawner spawner = Object.FindAnyObjectByType<CreatureSpawner>();

        if (spawner == null)
        {
            return;
        }

        SerializedObject serialized = new SerializedObject(spawner);
        SerializedProperty tiers = serialized.FindProperty("tiers");
        tiers.arraySize = 4;
        SetTier(tiers.GetArrayElementAtIndex(0), 40f, 0, 4f, 0f);
        SetTier(tiers.GetArrayElementAtIndex(1), 25f, 1, 4f, 8f);
        SetTier(tiers.GetArrayElementAtIndex(2), 10f, 2, 4.5f, 6f);
        SetTier(tiers.GetArrayElementAtIndex(3), 0f, 4, 5f, 4f);
        serialized.ApplyModifiedProperties();
    }

    private static void SetTier(SerializedProperty tier, float minSanity, int maxCreatures, float speed, float spawnInterval) // tek bir kademenin değerlerini yazar
    {
        tier.FindPropertyRelative("minSanity").floatValue = minSanity;
        tier.FindPropertyRelative("maxCreatures").intValue = maxCreatures;
        tier.FindPropertyRelative("speed").floatValue = speed;
        tier.FindPropertyRelative("spawnInterval").floatValue = spawnInterval;
    }

    private static void ApplyToPrefab<T>(string path, params (string field, float value)[] values) where T : Component // prefab'daki bileşene sayısal değerleri yazıp kaydeder
    {
        GameObject contents = PrefabUtility.LoadPrefabContents(path);
        T component = contents.GetComponent<T>();

        if (component != null)
        {
            WriteFloats(component, values);
            PrefabUtility.SaveAsPrefabAsset(contents, path);
        }

        PrefabUtility.UnloadPrefabContents(contents);
    }

    private static void Apply<T>(params (string field, float value)[] values) where T : Component // sahnedeki bileşene sayısal değerleri yazar
    {
        T component = Object.FindAnyObjectByType<T>();

        if (component != null)
        {
            WriteFloats(component, values);
        }
    }

    private static void WriteFloats(Object owner, params (string field, float value)[] values) // private serialized float alanlarına değer yazar
    {
        SerializedObject serialized = new SerializedObject(owner);

        foreach ((string field, float value) in values)
        {
            serialized.FindProperty(field).floatValue = value;
        }

        serialized.ApplyModifiedProperties();
    }
}

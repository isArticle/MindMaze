using UnityEngine;

public static class SpatialAudio
{
    private const float OcclusionPerWall = 0.55f;
    private const float OpenCutoff = 22000f;
    private const float ClosedCutoff = 700f;
    private const float OccludedVolume = 0.45f;

    private const int PoolSize = 10;
    private const float MinDistance = 2f;
    private const float MaxDistance = 45f;
    private const float MinMeasureDistance = 0.5f;

    private static readonly RaycastHit[] hits = new RaycastHit[8];

    private static Transform ear;
    private static ObjectPool<SfxVoice> pool;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken dinleyici önbelleğini temizler
    {
        ear = null;
        pool = null;
    }

    public static float Measure(Vector3 position) // dinleyiciyle ses kaynağı arasındaki duvar sayısına göre 0 (açık) ile 1 (tamamen kapalı) arası kapanma verir
    {
        if (ear == null)
        {
            AudioListener listener = Object.FindAnyObjectByType<AudioListener>();
            ear = listener != null ? listener.transform : null;
        }

        if (ear == null)
        {
            return 0f;
        }

        Vector3 toSource = position - ear.position;
        float distance = toSource.magnitude;

        if (distance < MinMeasureDistance)
        {
            return 0f;
        }

        int count = Physics.RaycastNonAlloc(ear.position, toSource / distance, hits, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float occlusion = 0f;

        for (int i = 0; i < count; i++)
        {
            occlusion += IsSolid(hits[i].collider) ? OcclusionPerWall : 0f;
        }

        return Mathf.Clamp01(occlusion);
    }

    public static float CutoffFor(float occlusion) // kapanma arttıkça yükselen sesleri keser (boğuk duyulur)
    {
        return Mathf.Lerp(OpenCutoff, ClosedCutoff, occlusion);
    }

    public static float VolumeFactorFor(float occlusion) // kapanma arttıkça sesi kısar
    {
        return Mathf.Lerp(1f, OccludedVolume, occlusion);
    }

    public static void PlayAt(AudioClip clip, Vector3 position, float volume, float pitch) // sesi havuzdaki bir kaynakla dünyada 3D çalar: arada duvar varsa kısık ve boğuk duyulur, uzaklaştıkça söner
    {
        float occlusion = Measure(position);
        SfxVoice voice = GetPool().Get(position, Quaternion.identity);
        voice.OnFinished += ReturnVoice;
        voice.Play(clip, volume * VolumeFactorFor(occlusion), pitch, CutoffFor(occlusion));
    }

    private static ObjectPool<SfxVoice> GetPool() // havuzu ilk kullanımda (ya da sahne yenilenince) kurar
    {
        if (pool == null || pool.Parent == null)
        {
            GameObject root = new GameObject("SfxPool");
            pool = new ObjectPool<SfxVoice>(BuildTemplate(root.transform), PoolSize, root.transform);
        }

        return pool;
    }

    private static SfxVoice BuildTemplate(Transform parent) // 3D ayarlı, pasif şablon ses kaynağı üretir (havuz bundan kopyalar)
    {
        GameObject template = new GameObject("SfxVoice");
        template.SetActive(false);
        template.transform.SetParent(parent, false);
        AudioSource source = template.AddComponent<AudioSource>();
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = MinDistance;
        source.maxDistance = MaxDistance;
        source.playOnAwake = false;
        template.AddComponent<AudioLowPassFilter>();
        return template.AddComponent<SfxVoice>();
    }

    private static void ReturnVoice(SfxVoice voice) // biten sesi havuza geri verir
    {
        voice.OnFinished -= ReturnVoice;
        pool.Return(voice);
    }

    private static bool IsSolid(Collider surface) // oyuncu, yaratık ve yerdeki eşya sesi kapatmaz; duvar, kapı, dolap kapatır
    {
        bool isActor = surface.GetComponentInParent<CharacterController>() != null || surface.GetComponentInParent<Creature>() != null;
        return !isActor && surface.GetComponentInParent<WorldItem>() == null;
    }
}

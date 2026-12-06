using UnityEngine;

public static class SpatialAudio
{
    private const float OcclusionPerWall = 0.55f;
    private const float OpenCutoff = 22000f;
    private const float ClosedCutoff = 700f;
    private const float OccludedVolume = 0.45f;

    private static readonly RaycastHit[] hits = new RaycastHit[8];
    private static Transform ear;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken dinleyici önbelleğini temizler
    {
        ear = null;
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

        if (distance < 0.5f)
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

    public static void PlayAt(AudioClip clip, Vector3 position, float volume, float pitch) // sesi dünyada bir noktada 3D çalar: arada duvar varsa kısık ve boğuk duyulur, uzaklaştıkça söner
    {
        float occlusion = Measure(position);
        GameObject holder = new GameObject("Sfx");
        holder.transform.position = position;

        AudioLowPassFilter filter = holder.AddComponent<AudioLowPassFilter>();
        filter.cutoffFrequency = CutoffFor(occlusion);

        AudioSource source = holder.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume * VolumeFactorFor(occlusion);
        source.pitch = pitch;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 2f;
        source.maxDistance = 45f;
        source.Play();

        Object.Destroy(holder, clip.length / Mathf.Max(pitch, 0.1f) + 0.2f);
    }

    private static bool IsSolid(Collider surface) // oyuncu, yaratık ve yerdeki eşya sesi kapatmaz; duvar, kapı, dolap kapatır
    {
        bool isActor = surface.GetComponentInParent<CharacterController>() != null || surface.GetComponentInParent<Creature>() != null;
        return !isActor && surface.GetComponentInParent<WorldItem>() == null;
    }
}

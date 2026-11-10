using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource heartbeatSource;
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioClip nightBell;
    [SerializeField] private AudioClip morningSound;

    [Header("Kalp atışı")]
    [SerializeField] private float heartbeatStartSanity = 70f;
    [SerializeField] private float heartbeatMinVolume = 0.2f;
    [SerializeField] private float heartbeatMaxVolume = 1f;
    [SerializeField] private float heartbeatMinPitch = 0.8f;
    [SerializeField] private float heartbeatMaxPitch = 1.8f;

    private bool hasReceivedFirstPhase;

    private void Start() // ambiyansı başlatır, kalp atışını döngüye ayarlar
    {
        ambienceSource.loop = true;
        ambienceSource.Play();
        heartbeatSource.loop = true;
    }

    private void OnEnable() // akıl sağlığı ve gece/gündüz event'lerine abone olur
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        DayNightCycle.OnPhaseChanged += HandlePhaseChanged;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        DayNightCycle.OnPhaseChanged -= HandlePhaseChanged;
    }

    private void HandleSanityChanged(float current, float max) // kalp atışının sesi ve hızı burada akıl sağlığına göre değişiyor
    {
        if (current >= heartbeatStartSanity)
        {
            heartbeatSource.Stop();
            return;
        }

        float intensity = 1f - current / heartbeatStartSanity;
        heartbeatSource.volume = Mathf.Lerp(heartbeatMinVolume, heartbeatMaxVolume, intensity);
        heartbeatSource.pitch = Mathf.Lerp(heartbeatMinPitch, heartbeatMaxPitch, intensity);

        if (!heartbeatSource.isPlaying)
        {
            heartbeatSource.Play();
        }
    }

    private void HandlePhaseChanged(DayPhase phase) // gece olunca çan, sabah olunca sabah sesi buradan çalıyor
    {
        if (!hasReceivedFirstPhase)
        {
            hasReceivedFirstPhase = true;
            return;
        }

        AudioClip clip = phase == DayPhase.Night ? nightBell : morningSound;
        effectsSource.PlayOneShot(clip);
    }
}

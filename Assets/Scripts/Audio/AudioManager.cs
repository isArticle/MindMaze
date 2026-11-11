using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource heartbeatSource;

    [Header("Kalp atışı")]
    [SerializeField] private float heartbeatStartSanity = 70f;
    [SerializeField] private float heartbeatMinVolume = 0.2f;
    [SerializeField] private float heartbeatMaxVolume = 1f;
    [SerializeField] private float heartbeatMinPitch = 0.8f;
    [SerializeField] private float heartbeatMaxPitch = 1.8f;

    private void OnEnable() // akıl sağlığı event'ine abone olur
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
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
}

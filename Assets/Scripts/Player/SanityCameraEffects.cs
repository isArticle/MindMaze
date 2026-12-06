using Unity.Cinemachine;
using UnityEngine;

public class SanityCameraEffects : MonoBehaviour
{
    [SerializeField] private CinemachineCamera virtualCamera;

    [Header("Dengesizlik: kamera yavaşça bir yana yatıp döner")]
    [SerializeField] private float driftStartSanity = 70f;
    [SerializeField] private float maxDrift = 2f;
    [SerializeField] private float driftSpeed = 0.1f;

    [Header("Titreme")]
    [SerializeField] private float tremorStartSanity = 40f;
    [SerializeField] private float maxTremor = 0.3f;
    [SerializeField] private float tremorSpeed = 12f;

    [Header("Kalp atışıyla görüş nabzı")]
    [SerializeField] private float pulseStartSanity = 25f;
    [SerializeField] private float maxPulseFov = 2.5f;
    [SerializeField] private float calmBeatsPerSecond = 1f;
    [SerializeField] private float panicBeatsPerSecond = 2.2f;

    private float baseFov;
    private float sanity = 100f;
    private float pulsePhase;

    private void Awake() // kameranın normal görüş açısını kaydeder
    {
        baseFov = virtualCamera.Lens.FieldOfView;
    }

    private void OnEnable() // akıl sağlığı event'ine abone olur
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
    }

    private void OnDisable() // aboneliği bırakır, kamerayı normale döndürür
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        ApplyLens(0f, baseFov);
    }

    private void HandleSanityChanged(float current, float max) // güncel akıl sağlığını kaydeder
    {
        sanity = current;
    }

    private void Update() // akıl sağlığına göre kameranın yatmasını, titremesini ve görüş nabzını hesaplar
    {
        float drift = Strength(driftStartSanity);
        float tremor = Strength(tremorStartSanity);
        float pulse = Strength(pulseStartSanity);

        float slowTilt = (Mathf.PerlinNoise(Time.time * driftSpeed, 0f) * 2f - 1f) * maxDrift * drift;
        float shake = (Mathf.PerlinNoise(0f, Time.time * tremorSpeed) * 2f - 1f) * maxTremor * tremor;

        pulsePhase += Mathf.Lerp(calmBeatsPerSecond, panicBeatsPerSecond, pulse) * Time.deltaTime * Mathf.PI * 2f;
        float beat = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(pulsePhase)), 4f);

        float effects = GameSettings.CameraEffects;
        ApplyLens((slowTilt + shake) * effects, baseFov - beat * maxPulseFov * pulse * effects);
    }

    private float Strength(float startSanity) // akıl sağlığı eşiğin altına indikçe 0'dan 1'e çıkan efekt gücü
    {
        return 1f - Mathf.Clamp01(sanity / startSanity);
    }

    private void ApplyLens(float dutch, float fieldOfView) // sanal kameranın yatma açısı ve görüş açısı buradan değişiyor
    {
        LensSettings lens = virtualCamera.Lens;
        lens.Dutch = dutch;
        lens.FieldOfView = fieldOfView;
        virtualCamera.Lens = lens;
    }
}

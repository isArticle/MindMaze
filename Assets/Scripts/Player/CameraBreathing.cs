using Unity.Cinemachine;
using UnityEngine;

public class CameraBreathing : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private Stamina stamina;
    [SerializeField] private CinemachineBasicMultiChannelPerlin noise;
    [SerializeField] private float moveThreshold = 0.5f;
    [SerializeField] private float blendSpeed = 3f;
    [SerializeField] private float movingFactor = 0.3f;

    [Header("Sakin nefes")]
    [SerializeField] private float calmAmplitude = 0.3f;
    [SerializeField] private float calmFrequency = 0.5f;

    [Header("Nefes nefese (enerji bitince)")]
    [SerializeField] private float pantAmplitude = 1.2f;
    [SerializeField] private float pantFrequency = 2.2f;

    private float exhaustion;

    private void OnEnable() // enerji event'ine abone olur
    {
        stamina.OnStaminaChanged += HandleStaminaChanged;
    }

    private void OnDisable() // event aboneliğini bırakır
    {
        stamina.OnStaminaChanged -= HandleStaminaChanged;
    }

    private void HandleStaminaChanged(float current, float max) // enerji azaldıkça yorgunluğu artırır
    {
        exhaustion = 1f - current / max;
    }

    private void Update() // nefesin gücü ve hızı buradan yorgunluğa göre değişiyor; yürürken daha az hissedilir
    {
        float amplitude = Mathf.Lerp(calmAmplitude, pantAmplitude, exhaustion);
        float frequency = Mathf.Lerp(calmFrequency, pantFrequency, exhaustion);

        if (IsMoving())
        {
            amplitude *= movingFactor;
        }

        float blend = blendSpeed * Time.deltaTime;
        noise.AmplitudeGain = Mathf.Lerp(noise.AmplitudeGain, amplitude * GameSettings.CameraEffects, blend);
        noise.FrequencyGain = Mathf.Lerp(noise.FrequencyGain, frequency, blend);
    }

    private bool IsMoving() // oyuncu yerde yürüyor mu
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        return controller.isGrounded && velocity.magnitude >= moveThreshold;
    }
}

using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private float magnitude = 0.08f;
    [SerializeField] private float jumpscareDuration = 0.45f;
    [SerializeField] private float jumpscareMagnitude = 0.2f;

    private Vector3 restPosition;
    private Coroutine shakeRoutine;

    private void Awake() // kameranın durgun konumunu kaydeder
    {
        restPosition = transform.localPosition;
    }

    private void OnEnable() // hasar ve jumpscare event'lerine abone olur
    {
        health.OnDamaged += HandleDamaged;
        PhantomCreature.OnJumpscare += HandleJumpscare;
    }

    private void OnDisable() // aboneliği bırakır, kamerayı yerine koyar
    {
        health.OnDamaged -= HandleDamaged;
        PhantomCreature.OnJumpscare -= HandleJumpscare;
        transform.localPosition = restPosition;
    }

    private void HandleDamaged(float amount) // hasar alınca kısa sarsıntı
    {
        Shake(duration, magnitude);
    }

    private void HandleJumpscare() // hayalet üstüne atılınca daha sert ve uzun sarsıntı
    {
        Shake(jumpscareDuration, jumpscareMagnitude);
    }

    private void Shake(float shakeDuration, float shakeMagnitude) // sarsıntıyı verilen süre ve güçle baştan başlatır
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
        }

        shakeRoutine = StartCoroutine(ShakeRoutine(shakeDuration, shakeMagnitude * GameSettings.CameraEffects));
    }

    private IEnumerator ShakeRoutine(float shakeDuration, float shakeMagnitude) // kamera buradan giderek azalan şekilde sarsılıyor
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float strength = shakeMagnitude * (1f - elapsed / shakeDuration);
            transform.localPosition = restPosition + Random.insideUnitSphere * strength;
            yield return null;
        }

        transform.localPosition = restPosition;
    }
}

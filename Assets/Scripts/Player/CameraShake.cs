using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private float magnitude = 0.08f;

    private Vector3 restPosition;
    private Coroutine shakeRoutine;

    private void Awake() // kameranın durgun konumunu kaydeder
    {
        restPosition = transform.localPosition;
    }

    private void OnEnable() // hasar event'ine abone olur
    {
        health.OnDamaged += HandleDamaged;
    }

    private void OnDisable() // aboneliği bırakır, kamerayı yerine koyar
    {
        health.OnDamaged -= HandleDamaged;
        transform.localPosition = restPosition;
    }

    private void HandleDamaged(float amount) // hasar alınca sarsıntıyı baştan başlatır
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
        }

        shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine() // kamera buradan giderek azalan şekilde sarsılıyor
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float strength = magnitude * (1f - elapsed / duration);
            transform.localPosition = restPosition + Random.insideUnitSphere * strength;
            yield return null;
        }

        transform.localPosition = restPosition;
    }
}

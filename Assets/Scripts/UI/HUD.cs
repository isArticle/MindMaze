using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Health health;

    [Header("Hasar flaşı")]
    [SerializeField] private Image damageFlash;
    [SerializeField] private float flashAlpha = 0.4f;
    [SerializeField] private float flashDuration = 0.4f;
    [SerializeField] private float jumpscareFlashAlpha = 0.75f;
    [SerializeField] private float jumpscareFlashDuration = 0.7f;

    [Header("Akıl sağlığı kararması")]
    [SerializeField] private Volume volume;
    [SerializeField] private float minVignette = 0.15f;
    [SerializeField] private float maxVignette = 0.6f;

    private UnityEngine.Rendering.Universal.Vignette vignette;
    private Coroutine flashRoutine;

    private void Awake() // Vignette efektini alır, flaşı gizler
    {
        volume.profile.TryGet(out vignette);
        SetFlashAlpha(0f);
    }

    private void OnEnable() // hasar, jumpscare ve akıl sağlığı event'lerine abone olur
    {
        health.OnDamaged += HandleDamaged;
        PhantomCreature.OnJumpscare += HandleJumpscare;
        SanitySystem.OnSanityChanged += HandleSanityChanged;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        health.OnDamaged -= HandleDamaged;
        PhantomCreature.OnJumpscare -= HandleJumpscare;
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
    }

    private void HandleDamaged(float amount) // hasar alınca ekran kırmızı yanıp söner
    {
        Flash(flashAlpha, flashDuration);
    }

    private void HandleJumpscare() // hayalet üstüne atılınca ekran sert ve uzun kızarır
    {
        Flash(jumpscareFlashAlpha, jumpscareFlashDuration);
    }

    private void Flash(float alpha, float duration) // flaşı verilen güç ve süreyle baştan başlatır
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRoutine(alpha, duration));
    }

    private IEnumerator FlashRoutine(float alpha, float duration) // kırmızı flaş buradan yavaşça kayboluyor
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            SetFlashAlpha(Mathf.Lerp(alpha, 0f, elapsed / duration));
            yield return null;
        }

        SetFlashAlpha(0f);
    }

    private void SetFlashAlpha(float alpha) // kırmızı flaş görüntüsünün saydamlığını ayarlar
    {
        Color color = damageFlash.color;
        color.a = alpha;
        damageFlash.color = color;
    }

    private void HandleSanityChanged(float current, float max) // akıl sağlığı düştükçe ekran kenarları kararır
    {
        if (vignette != null)
        {
            float darkness = 1f - current / max;
            vignette.intensity.Override(Mathf.Lerp(minVignette, maxVignette, darkness));
        }
    }
}

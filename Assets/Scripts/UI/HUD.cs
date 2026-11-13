using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Stamina stamina;

    [Header("Barlar")]
    [SerializeField] private Image healthFill;
    [SerializeField] private Image staminaFill;
    [SerializeField] private Image sanityFill;

    [Header("Etkileşim")]
    [SerializeField] private TMP_Text promptLabel;
    [SerializeField] private Image holdCircle;

    [Header("Akıl sağlığı kararması")]
    [SerializeField] private Volume volume;
    [SerializeField] private float minVignette = 0.15f;
    [SerializeField] private float maxVignette = 0.6f;

    private Vignette vignette;

    private void Awake() // Vignette efektini alır, yazıyı ve çemberi gizler
    {
        volume.profile.TryGet(out vignette);
        ShowPrompt(string.Empty);
        ShowHoldProgress(0f);
    }

    private void OnEnable() // can, enerji, akıl sağlığı ve etkileşim event'lerine abone olur
    {
        health.OnHealthChanged += HandleHealthChanged;
        stamina.OnStaminaChanged += HandleStaminaChanged;
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        PlayerInteractor.OnPromptChanged += ShowPrompt;
        PlayerInteractor.OnHoldProgressChanged += ShowHoldProgress;
        PillUse.OnHoldProgressChanged += ShowHoldProgress;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        health.OnHealthChanged -= HandleHealthChanged;
        stamina.OnStaminaChanged -= HandleStaminaChanged;
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        PlayerInteractor.OnPromptChanged -= ShowPrompt;
        PlayerInteractor.OnHoldProgressChanged -= ShowHoldProgress;
        PillUse.OnHoldProgressChanged -= ShowHoldProgress;
    }

    private void HandleHealthChanged(float current, float max) // can barı görüntüsü buradan değişiyor
    {
        healthFill.fillAmount = current / max;
    }

    private void HandleStaminaChanged(float current, float max) // stamina bar görüntüsü buradan değişiyor
    {
        staminaFill.fillAmount = current / max;
    }

    private void HandleSanityChanged(float current, float max) // akıl sağlığı barı ve ekran kenarlarının kararması buradan değişiyor
    {
        sanityFill.fillAmount = current / max;

        if (vignette != null)
        {
            float darkness = 1f - current / max;
            vignette.intensity.Override(Mathf.Lerp(minVignette, maxVignette, darkness));
        }
    }

    private void ShowPrompt(string text) // ortadaki etkileşim yazısı buradan değişiyor
    {
        promptLabel.text = text;
        promptLabel.enabled = !string.IsNullOrEmpty(text);
    }

    private void ShowHoldProgress(float progress) // basılı tutma çemberi buradan doluyor
    {
        holdCircle.fillAmount = progress;
        holdCircle.enabled = progress > 0f;
    }
}

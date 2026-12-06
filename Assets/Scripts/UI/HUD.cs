using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Stamina stamina;

    [Header("Eski arayüz (Classic HUD ayarı açıkken görünür)")]
    [SerializeField] private GameObject statusBars;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private TMP_Text sealCounter;

    [Header("Barlar")]
    [SerializeField] private Image healthFill;
    [SerializeField] private Image staminaFill;
    [SerializeField] private Image sanityFill;

    [Header("Etkileşim")]
    [SerializeField] private TMP_Text promptLabel;
    [SerializeField] private Image holdCircle;

    [Header("Meşale yeteneği göstergesi")]
    [SerializeField] private Image leftSkillIcon;
    [SerializeField] private Image rightSkillIcon;
    [SerializeField] private Color skillReadyColor = new Color(1f, 0.6f, 0.15f, 0.9f);
    [SerializeField] private Color skillChargingColor = new Color(1f, 1f, 1f, 0.3f);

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

    private Vignette vignette;
    private Coroutine flashRoutine;

    private void Awake() // Vignette efektini alır, yazıyı ve çemberi gizler
    {
        volume.profile.TryGet(out vignette);
        ShowPrompt(string.Empty);
        ShowHoldProgress(0f);
        SetFlashAlpha(0f);
        ShowSkillReadiness(Hand.Left, -1f);
        ShowSkillReadiness(Hand.Right, -1f);
        ApplyMode();
    }

    private void OnEnable() // can, enerji, akıl sağlığı ve etkileşim event'lerine abone olur
    {
        health.OnHealthChanged += HandleHealthChanged;
        health.OnDamaged += HandleDamaged;
        PhantomCreature.OnJumpscare += HandleJumpscare;
        stamina.OnStaminaChanged += HandleStaminaChanged;
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        PlayerInteractor.OnPromptChanged += ShowPrompt;
        PlayerInteractor.OnHoldProgressChanged += ShowHoldProgress;
        PillUse.OnHoldProgressChanged += ShowHoldProgress;
        TorchSkill.OnReadinessChanged += ShowSkillReadiness;
        GameSettings.OnChanged += ApplyMode;
        SealSocket.OnSealPlaced += HandleSealPlaced;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        health.OnHealthChanged -= HandleHealthChanged;
        health.OnDamaged -= HandleDamaged;
        PhantomCreature.OnJumpscare -= HandleJumpscare;
        stamina.OnStaminaChanged -= HandleStaminaChanged;
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        PlayerInteractor.OnPromptChanged -= ShowPrompt;
        PlayerInteractor.OnHoldProgressChanged -= ShowHoldProgress;
        PillUse.OnHoldProgressChanged -= ShowHoldProgress;
        TorchSkill.OnReadinessChanged -= ShowSkillReadiness;
        GameSettings.OnChanged -= ApplyMode;
        SealSocket.OnSealPlaced -= HandleSealPlaced;
    }

    private void ApplyMode() // eski arayüz (barlar, nişangâh, yazı, sayaç) sadece Classic HUD açıkken görünür
    {
        bool classic = GameSettings.ClassicHud;
        SetActive(statusBars, classic);
        SetActive(crosshair, classic);
        SetActive(sealCounter != null ? sealCounter.gameObject : null, classic);
        UpdateSealCounter();

        if (!classic)
        {
            ShowPrompt(string.Empty);
            ShowHoldProgress(0f);
        }
    }

    private static void SetActive(GameObject target, bool active) // obje varsa açar ya da kapatır
    {
        if (target != null)
        {
            target.SetActive(active);
        }
    }

    private void HandleSealPlaced(SealSocket socket) // mühür takılınca sayaç güncellenir
    {
        UpdateSealCounter();
    }

    private void UpdateSealCounter() // "Seals 1/4" sayacını yazar
    {
        if (sealCounter != null)
        {
            sealCounter.text = "Seals " + SealSocket.CountFilled() + "/" + SealSocket.Total;
        }
    }

    private void HandleHealthChanged(float current, float max) // can barı görüntüsü buradan değişiyor
    {
        healthFill.fillAmount = current / max;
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

    private void ShowSkillReadiness(Hand hand, float readiness) // meşale yeteneği göstergesi buradan doluyor, hazır olunca renk değiştiriyor
    {
        Image icon = hand == Hand.Left ? leftSkillIcon : rightSkillIcon;

        if (icon == null)
        {
            return;
        }

        icon.enabled = readiness >= 0f && GameSettings.ClassicHud;
        icon.fillAmount = readiness;
        icon.color = readiness >= 1f ? skillReadyColor : skillChargingColor;
    }

    private void ShowPrompt(string text) // ortadaki etkileşim yazısı buradan değişiyor
    {
        promptLabel.text = text;
        promptLabel.enabled = !string.IsNullOrEmpty(text) && GameSettings.ClassicHud;
    }

    private void ShowHoldProgress(float progress) // basılı tutma çemberi buradan doluyor
    {
        holdCircle.fillAmount = progress;
        holdCircle.enabled = progress > 0f && GameSettings.ClassicHud;
    }
}

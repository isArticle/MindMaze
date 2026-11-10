using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Stamina stamina;
    [SerializeField] private Image healthFill;
    [SerializeField] private Image staminaFill;
    [SerializeField] private Image sanityFill;

    private void OnEnable() // can, enerji ve akıl sağlığı event'lerine abone olur
    {
        health.OnHealthChanged += HandleHealthChanged;
        stamina.OnStaminaChanged += HandleStaminaChanged;
        SanitySystem.OnSanityChanged += HandleSanityChanged;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        health.OnHealthChanged -= HandleHealthChanged;
        stamina.OnStaminaChanged -= HandleStaminaChanged;
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
    }

    private void HandleHealthChanged(float current, float max) // can barı görüntüsü buradan değişiyor
    {
        SetFill(healthFill, current, max);
    }

    private void HandleStaminaChanged(float current, float max) // stamina bar görüntüsü buradan değişiyor
    {
        SetFill(staminaFill, current, max);
    }

    private void HandleSanityChanged(float current, float max) // akıl sağlığı barı görüntüsü buradan değişiyor
    {
        SetFill(sanityFill, current, max);
    }

    private static void SetFill(Image fill, float current, float max) // barın doluluk oranını ayarlar
    {
        fill.fillAmount = current / max;
    }
}

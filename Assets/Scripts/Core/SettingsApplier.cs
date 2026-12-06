using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SettingsApplier : MonoBehaviour
{
    [SerializeField] private Volume volume;
    [Tooltip("Parlaklık ayarı (-1..1) bu çarpanla ekran pozlamasına (EV) çevrilir.")]
    [SerializeField] private float exposureRange = 1.5f;

    private ColorAdjustments adjustments;

    private void Awake() // renk ayarı efektini alır
    {
        volume.profile.TryGet(out adjustments);
    }

    private void OnEnable() // ayar değişimlerini dinler, mevcut ayarları uygular
    {
        GameSettings.OnChanged += Apply;
        Apply();
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        GameSettings.OnChanged -= Apply;
    }

    private void Apply() // genel sesi ve parlaklığı ayarlara göre uygular
    {
        AudioListener.volume = GameSettings.MasterVolume;

        if (adjustments != null)
        {
            adjustments.postExposure.Override(GameSettings.Brightness * exposureRange);
        }
    }
}

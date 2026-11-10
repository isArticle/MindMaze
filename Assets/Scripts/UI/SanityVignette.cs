using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Volume))]
public class SanityVignette : MonoBehaviour
{
    [SerializeField] private float minIntensity = 0.15f;
    [SerializeField] private float maxIntensity = 0.6f;

    private Vignette vignette;

    private void Awake() // Volume'dan Vignette efektini alır
    {
        Volume volume = GetComponent<Volume>();
        volume.profile.TryGet(out vignette);
    }

    private void OnEnable() // akıl sağlığı event'ine abone olur
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
    }

    private void HandleSanityChanged(float current, float max) // ekran kenarlarının kararması buradan değişiyor
    {
        if (vignette == null)
        {
            return;
        }

        float darkness = 1f - current / max;
        vignette.intensity.Override(Mathf.Lerp(minIntensity, maxIntensity, darkness));
    }
}

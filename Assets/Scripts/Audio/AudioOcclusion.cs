using UnityEngine;

public class AudioOcclusion : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioLowPassFilter lowPass;
    [SerializeField] private float checkInterval = 0.15f;
    [SerializeField] private float smoothing = 8f;

    private float baseVolume;
    private float target;
    private float shown;
    private float nextCheck;

    private void Awake() // kaynağın özgün ses seviyesini saklar, filtre yoksa ekler; ses dosyası yoksa filtreyi kapatıp kendini durdurur (boş kaynakta filtre uyarı verir)
    {
        baseVolume = source.volume;

        if (source.clip == null)
        {
            if (lowPass != null)
            {
                lowPass.enabled = false;
            }

            enabled = false;
            return;
        }

        if (lowPass == null)
        {
            lowPass = source.gameObject.AddComponent<AudioLowPassFilter>();
        }
    }

    private void Update() // belirli aralıkla duvar sayısına bakar, kapanmayı yumuşakça uygulayıp sesi kısar ve boğar
    {
        if (source.clip == null)
        {
            return;
        }

        if (Time.time >= nextCheck)
        {
            nextCheck = Time.time + checkInterval;
            target = SpatialAudio.Measure(transform.position);
        }

        shown = Mathf.MoveTowards(shown, target, smoothing * Time.deltaTime * 0.1f);
        lowPass.cutoffFrequency = SpatialAudio.CutoffFor(shown);
        source.volume = baseVolume * SpatialAudio.VolumeFactorFor(shown);
    }
}

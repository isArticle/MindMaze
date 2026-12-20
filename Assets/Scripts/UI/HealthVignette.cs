using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class HealthVignette : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image edges;
    [SerializeField] private Volume volume;
    [Tooltip("Can oranı bunun altına inince kenarlar kızarmaya başlar.")]
    [SerializeField] private float startRatio = 0.7f;
    [SerializeField] private float maxAlpha = 0.85f;
    [Tooltip("Can oranı bunun altına inince renkler solmaya başlar.")]
    [SerializeField] private float desaturateBelow = 0.4f;
    [SerializeField] private float minSaturation = -70f;
    [SerializeField] private float pulseSpeed = 2.5f;
    [SerializeField] private float pulseAmount = 0.15f;
    [SerializeField] private int textureSize = 128;
    [SerializeField] private Color edgeColor = new Color(0.55f, 0f, 0f, 1f);
    [Tooltip("Kenar dokusunda saydamlığın başladığı ve tam opak olduğu merkez uzaklığı (yarıçap oranı).")]
    [SerializeField] private float edgeInner = 0.5f;
    [SerializeField] private float edgeOuter = 1.2f;

    private ColorAdjustments adjustments;
    private float severity;

    private void Awake() // kenar dokusunu kodla üretir, renk ayarı efektini alır
    {
        edges.sprite = CreateEdgeSprite();
        edges.raycastTarget = false;
        volume.profile.TryGet(out adjustments);
        SetAlpha(0f);
    }

    private void OnEnable() // can değişimini dinler
    {
        health.OnHealthChanged += HandleHealthChanged;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        health.OnHealthChanged -= HandleHealthChanged;
    }

    private void Update() // kenarlar can azaldıkça kalp atışı gibi nabız atar
    {
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed * (1f + severity)) * pulseAmount * severity;
        SetAlpha(severity * maxAlpha * pulse);
    }

    private void HandleHealthChanged(float current, float max) // can azaldıkça kızarma ve renk solması burada artıyor
    {
        float ratio = current / max;
        severity = Mathf.Clamp01((startRatio - ratio) / startRatio);

        if (adjustments != null)
        {
            float faded = Mathf.Clamp01((desaturateBelow - ratio) / desaturateBelow);
            adjustments.saturation.Override(Mathf.Lerp(0f, minSaturation, faded));
        }
    }

    private void SetAlpha(float alpha) // kırmızı kenarın saydamlığını ayarlar
    {
        Color color = edgeColor;
        color.a = Mathf.Clamp01(alpha);
        edges.color = color;
    }

    private Sprite CreateEdgeSprite() // ortası saydam, kenarları opak yuvarlak geçişli doku üretir
    {
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        float half = textureSize / 2f;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edgeInner, edgeOuter, distance));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, textureSize, textureSize), new Vector2(0.5f, 0.5f));
    }
}

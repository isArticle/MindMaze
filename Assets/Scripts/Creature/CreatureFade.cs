using System.Collections;
using UnityEngine;

public class CreatureFade : MonoBehaviour
{
    [SerializeField] private string modelName = "Model";
    [Tooltip("Doğunca yaratığın yoktan görünür olma süresi (sn).")]
    [SerializeField] private float fadeInDuration = 2.5f;
    [Tooltip("Görünürlük eğrisi: yatay süre oranı, dikey saydamlık oranı.")]
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Renderer[] renderers;
    private Color[] baseColors;
    private MaterialPropertyBlock block;

    private void Awake() // modelin renderer'larını ve materyaldeki saydamlık değerlerini alır
    {
        block = new MaterialPropertyBlock();

        Transform model = transform.Find(modelName);

        if (model == null)
        {
            return;
        }

        renderers = model.GetComponentsInChildren<Renderer>(true);
        baseColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            baseColors[i] = renderers[i].sharedMaterial.GetColor("_BaseColor");
        }
    }

    private void OnEnable() // havuzdan çıkınca yaratık görünmez başlar ve yavaşça belirir
    {
        if (renderers != null)
        {
            StartCoroutine(FadeIn());
        }
    }

    private IEnumerator FadeIn() // saydamlığı süre boyunca eğriye göre sıfırdan materyal değerine çıkarır
    {
        float elapsed = 0f;
        SetVisibility(0f);

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            SetVisibility(fadeCurve.Evaluate(elapsed / fadeInDuration));
            yield return null;
        }

        SetVisibility(1f);
    }

    private void SetVisibility(float amount) // her renderer'ın alfasını materyaldeki değerin amount katına ayarlar
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Color color = baseColors[i];
            color.a *= amount;
            renderers[i].GetPropertyBlock(block);
            block.SetColor("_BaseColor", color);
            renderers[i].SetPropertyBlock(block);
        }
    }
}

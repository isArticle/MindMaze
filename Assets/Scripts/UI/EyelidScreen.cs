using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EyelidScreen : MonoBehaviour
{
    [SerializeField] private RectTransform topLid;
    [SerializeField] private RectTransform bottomLid;
    [SerializeField] private Image monitorLine;
    [SerializeField] private float closeDuration = 1.2f;
    [SerializeField] private float lineFadeDuration = 0.5f;
    [SerializeField] private Color lineColor = new Color(0.22f, 0.88f, 0.54f, 1f);

    private void OnEnable() // ekran açılınca gözler kapanır, ardından monitör düz çizgiye geçer
    {
        SetLineAlpha(0f);
        SetLidHeight(0f);
        StartCoroutine(CloseRoutine());
    }

    private IEnumerator CloseRoutine() // dünya donmuşken gerçek zamanla göz kapaklarını indirir, çizgiyi belirtir
    {
        float fullHeight = ((RectTransform)transform).rect.height / 2f + 2f;

        for (float time = 0f; time < closeDuration; time += Time.unscaledDeltaTime)
        {
            SetLidHeight(Mathf.SmoothStep(0f, fullHeight, time / closeDuration));
            yield return null;
        }

        SetLidHeight(fullHeight);

        for (float time = 0f; time < lineFadeDuration; time += Time.unscaledDeltaTime)
        {
            SetLineAlpha(time / lineFadeDuration);
            yield return null;
        }

        SetLineAlpha(1f);
    }

    private void SetLineAlpha(float alpha) // monitör çizgisinin saydamlığını ayarlar
    {
        Color color = lineColor;
        color.a = alpha;
        monitorLine.color = color;
    }

    private void SetLidHeight(float height) // iki göz kapağının yüksekliğini ayarlar
    {
        topLid.sizeDelta = new Vector2(0f, height);
        bottomLid.sizeDelta = new Vector2(0f, height);
    }
}

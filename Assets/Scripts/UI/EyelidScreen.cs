using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EyelidScreen : MonoBehaviour
{
    [SerializeField] private RectTransform topLid;
    [SerializeField] private RectTransform bottomLid;
    [SerializeField] private Image monitorLine;
    [Tooltip("Eski arayüz açıkken gösterilecek yazı.")]
    [SerializeField] private GameObject classicText;
    [SerializeField] private float closeDuration = 1.2f;
    [SerializeField] private float lineFadeDuration = 0.5f;

    private void OnEnable() // ekran açılınca gözler kapanır, ardından monitör düz çizgiye geçer
    {
        classicText.SetActive(GameSettings.ClassicHud);
        monitorLine.color = new Color(0.22f, 0.88f, 0.54f, 0f);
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
            monitorLine.color = new Color(0.22f, 0.88f, 0.54f, time / lineFadeDuration);
            yield return null;
        }

        monitorLine.color = new Color(0.22f, 0.88f, 0.54f, 1f);
    }

    private void SetLidHeight(float height) // iki göz kapağının yüksekliğini ayarlar
    {
        topLid.sizeDelta = new Vector2(0f, height);
        bottomLid.sizeDelta = new Vector2(0f, height);
    }
}

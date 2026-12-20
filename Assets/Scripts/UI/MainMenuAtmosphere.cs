using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuAtmosphere : MonoBehaviour
{
    [SerializeField] private Image vignette;
    [SerializeField] private TMP_Text[] whispers;
    [SerializeField] private string[] whisperKeys;
    [SerializeField] private float flickerSpeed = 0.6f;
    [SerializeField] private Vector2 vignetteAlpha = new Vector2(0.5f, 0.8f);
    [SerializeField] private float whisperDuration = 5f;
    [SerializeField] private float whisperAlpha = 0.45f;
    [SerializeField] private float whisperSway = 36f;
    [SerializeField] private float whisperTilt = 4f;
    [Tooltip("Ekran kenarından bu kadar içeride kalır.")]
    [SerializeField] private float screenPadding = 40f;
    [SerializeField] private float centerClearance = 240f;
    [SerializeField] private float topLimit = 60f;
    [SerializeField] private float bottomLimit = -400f;

    [Header("Alt yazı: isimler sırayla belirir ve silinir")]
    [SerializeField] private TMP_Text credit;
    [SerializeField] private string[] creditLines;
    [SerializeField] private float creditHold = 2.2f;
    [SerializeField] private float creditFade = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float creditAlpha = 0.6f;

    private void OnEnable() // fısıltı döngüsünü başlatır
    {
        StartCoroutine(WhisperRoutine());
        StartCoroutine(CreditRoutine());
    }

    private void Update() // kenar karartması mum ışığı gibi yavaşça titrer
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0.3f);
        Color color = vignette.color;
        color.a = Mathf.Lerp(vignetteAlpha.x, vignetteAlpha.y, noise);
        vignette.color = color;
    }

    private IEnumerator WhisperRoutine() // duvara yazılmış bir cümle ortaya çıkıp hafifçe gidip gelir, sonra silinir
    {
        if (whispers.Length == 0 || whisperKeys.Length == 0)
        {
            yield break;
        }

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(0.8f, 2.2f));
            TMP_Text whisper = whispers[Random.Range(0, whispers.Length)];
            whisper.text = Localization.Get(whisperKeys[Random.Range(0, whisperKeys.Length)]);
            float width = whisper.GetPreferredValues(whisper.text).x + 20f;
            whisper.rectTransform.sizeDelta = new Vector2(width, whisper.rectTransform.sizeDelta.y);
            Vector2 start = PickPosition(whisper);
            whisper.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-whisperTilt, whisperTilt));
            yield return Show(whisper, start);
        }
    }

    private Vector2 PickPosition(TMP_Text text) // yazının tamamı ekranda kalacak, ortadaki düğmelere ve başlığa gelmeyecek rastgele bir nokta seçer
    {
        float half = text.rectTransform.sizeDelta.x / 2f;
        float screenHalf = ((RectTransform)text.canvas.rootCanvas.transform).rect.width / 2f;
        float nearest = half + centerClearance;
        float farthest = screenHalf - half - whisperSway - screenPadding;
        float side = Random.value < 0.5f ? -1f : 1f;
        float x = farthest > nearest ? Random.Range(nearest, farthest) : Mathf.Max(0f, farthest);
        return new Vector2(side * x, Random.Range(bottomLimit, topLimit));
    }

    private IEnumerator CreditRoutine() // alt yazıdaki isimleri sırayla belirtip silikleştirir
    {
        if (credit == null || creditLines.Length == 0)
        {
            yield break;
        }

        int index = 0;

        while (true)
        {
            credit.text = creditLines[index];
            yield return FadeText(credit, 0f, creditAlpha, creditFade);
            yield return new WaitForSeconds(creditHold);
            yield return FadeText(credit, creditAlpha, 0f, creditFade);
            index = (index + 1) % creditLines.Length;
        }
    }

    private IEnumerator FadeText(TMP_Text text, float from, float to, float seconds) // yazının saydamlığını yumuşakça değiştirir
    {
        for (float time = 0f; time < seconds; time += Time.deltaTime)
        {
            text.alpha = Mathf.Lerp(from, to, time / seconds);
            yield return null;
        }

        text.alpha = to;
    }

    private IEnumerator Show(TMP_Text text, Vector2 start) // yazıyı belirip silinirken sağa sola gezdirir
    {
        float direction = Random.value < 0.5f ? -1f : 1f;

        for (float time = 0f; time < whisperDuration; time += Time.deltaTime)
        {
            float progress = time / whisperDuration;
            Color color = text.color;
            color.a = Mathf.Sin(progress * Mathf.PI) * whisperAlpha;
            text.color = color;
            text.rectTransform.anchoredPosition = start + new Vector2(Mathf.Sin(progress * Mathf.PI * 2f) * whisperSway * direction, 0f);
            yield return null;
        }

        Color hidden = text.color;
        hidden.a = 0f;
        text.color = hidden;
    }
}

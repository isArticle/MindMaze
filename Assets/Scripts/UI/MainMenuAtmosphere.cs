using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuAtmosphere : MonoBehaviour
{
    [SerializeField] private RectTransform title;
    [SerializeField] private Image vignette;
    [SerializeField] private RectTransform sanityFill;
    [SerializeField] private TMP_Text[] whispers;
    [SerializeField] private string[] whisperKeys;
    [SerializeField] private float cycleSeconds = 16f;
    [SerializeField] private float lowestSanity = 0.12f;
    [SerializeField] private float maxTitleShake = 3f;
    [SerializeField] private Vector2 whisperRange = new Vector2(700f, 380f);
    [SerializeField] private float whisperDuration = 4f;
    [SerializeField] private float whisperAlpha = 0.45f;

    private float sanity = 1f;

    private void OnEnable() // fısıltı döngüsünü başlatır
    {
        StartCoroutine(WhisperRoutine());
    }

    private void Update() // akıl sağlığı yavaşça düşüp yükselir: kenarlar kararır, kalp atışı hızlanır, başlık titrer
    {
        sanity = Mathf.Lerp(lowestSanity, 1f, (Mathf.Cos(Time.time * Mathf.PI * 2f / cycleSeconds) + 1f) / 2f);
        float fear = 1f - sanity;
        float pulse = Mathf.Sin(Time.time * (2f + fear * 6f)) * 0.5f + 0.5f;

        Color color = vignette.color;
        color.a = Mathf.Lerp(0.15f, 0.6f, fear) + pulse * 0.08f * (0.4f + fear);
        vignette.color = color;
        sanityFill.anchorMax = new Vector2(sanity, 1f);
        title.localRotation = Quaternion.Euler(0f, 0f, (Mathf.PerlinNoise(Time.time * 6f, 0f) - 0.5f) * 2f * maxTitleShake * fear);
    }

    private IEnumerator WhisperRoutine() // rastgele bir fısıltıyı rastgele yerde belirtip silikleştirir
    {
        if (whispers.Length == 0 || whisperKeys.Length == 0)
        {
            yield break;
        }

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1.5f, 3.5f));
            TMP_Text whisper = whispers[Random.Range(0, whispers.Length)];
            whisper.text = Localization.Get(whisperKeys[Random.Range(0, whisperKeys.Length)]);
            whisper.rectTransform.anchoredPosition = new Vector2(Random.Range(-whisperRange.x, whisperRange.x), Random.Range(-whisperRange.y, whisperRange.y));
            yield return Fade(whisper, 0f, whisperAlpha, whisperDuration / 2f);
            yield return Fade(whisper, whisperAlpha, 0f, whisperDuration / 2f);
        }
    }

    private IEnumerator Fade(TMP_Text text, float from, float to, float duration) // yazının saydamlığını yumuşakça değiştirir
    {
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            Color color = text.color;
            color.a = Mathf.Lerp(from, to, time / duration);
            text.color = color;
            yield return null;
        }
    }
}

using System.Collections;
using UnityEngine;

public class FogController : MonoBehaviour
{
    [SerializeField] private float mazeDensity = 0.06f;
    [SerializeField] private float roomDensity = 0f;
    [SerializeField] private float fadeDuration = 1.5f;

    private Coroutine fadeRoutine;

    private void Awake() // oyuncu base'de başladığı için sisi kapalı başlatır
    {
        RenderSettings.fogDensity = roomDensity;
    }

    private void OnEnable() // kare giriş/çıkış event'lerine abone olur
    {
        FogZone.OnPlayerEntered += HandlePlayerEntered;
        FogZone.OnPlayerExited += HandlePlayerExited;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        FogZone.OnPlayerEntered -= HandlePlayerEntered;
        FogZone.OnPlayerExited -= HandlePlayerExited;
    }

    private void HandlePlayerEntered() // karede sis kalkıyor
    {
        FadeTo(roomDensity);
    }

    private void HandlePlayerExited() // labirentte sis geri geliyor
    {
        FadeTo(mazeDensity);
    }

    private void FadeTo(float targetDensity) // yarım kalan geçişi durdurup yenisini başlatır
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(FadeRoutine(targetDensity));
    }

    private IEnumerator FadeRoutine(float targetDensity) // sis yoğunluğu buradan yavaşça değişiyor
    {
        float startDensity = RenderSettings.fogDensity;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            RenderSettings.fogDensity = Mathf.Lerp(startDensity, targetDensity, elapsed / fadeDuration);
            yield return null;
        }

        RenderSettings.fogDensity = targetDensity;
    }
}

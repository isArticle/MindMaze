using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    [SerializeField] private float fadeOutSeconds = 0.6f;
    [SerializeField] private float fadeInSeconds = 0.8f;
    [SerializeField] private int sortingOrder = 1000;

    private static SceneFader instance;
    private CanvasGroup group;
    private bool isLoading;

    public static bool IsLoading => instance != null && instance.isLoading; // sahne geçişi sürerken true (menüler girdiyi yok sayar)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Domain Reload kapalıyken Play'ler arası static referansı temizler
    {
        instance = null;
    }

    public static void Load(int buildIndex) // sahneyi kararıp açılarak yükler
    {
        SceneFader fader = EnsureInstance();
        fader.StartCoroutine(fader.LoadRoutine(() => SceneManager.LoadSceneAsync(buildIndex)));
    }

    public static void Load(string sceneName) // sahneyi adıyla, kararıp açılarak yükler
    {
        SceneFader fader = EnsureInstance();
        fader.StartCoroutine(fader.LoadRoutine(() => SceneManager.LoadSceneAsync(sceneName)));
    }

    private static SceneFader EnsureInstance() // kalıcı kararma perdesini ilk kullanımda kurar
    {
        if (instance != null)
        {
            return instance;
        }

        GameObject created = new GameObject("SceneFader");
        DontDestroyOnLoad(created);
        instance = created.AddComponent<SceneFader>();
        instance.BuildOverlay();
        return instance;
    }

    private void BuildOverlay() // tam ekran siyah perdeyi (en üstte, tıkları keser) hazırlar
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        gameObject.AddComponent<GraphicRaycaster>();
        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;

        GameObject panel = new GameObject("Black", typeof(RectTransform));
        panel.transform.SetParent(transform, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panel.AddComponent<Image>().color = Color.black;
    }

    private IEnumerator LoadRoutine(Func<AsyncOperation> startLoad) // kararır, sahneyi yükler, yeni sahne açılınca perdeyi kaldırır
    {
        if (isLoading)
        {
            yield break;
        }

        isLoading = true;
        group.blocksRaycasts = true;
        yield return Fade(0f, 1f, fadeOutSeconds);
        AsyncOperation operation = startLoad();

        while (!operation.isDone)
        {
            yield return null;
        }

        yield return Fade(1f, 0f, fadeInSeconds);
        group.blocksRaycasts = false;
        isLoading = false;
    }

    private IEnumerator Fade(float from, float to, float seconds) // perde saydamlığını gerçek zamanla değiştirir (oyun donmuşken de çalışır)
    {
        float time = 0f;

        while (time < seconds)
        {
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, time / seconds);
            yield return null;
        }

        group.alpha = to;
    }
}

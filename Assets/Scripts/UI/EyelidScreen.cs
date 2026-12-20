using System.Collections;
using UnityEngine;

public class EyelidScreen : MonoBehaviour
{
    [SerializeField] private RectTransform topLid;
    [SerializeField] private RectTransform bottomLid;
    [SerializeField] private EcgTrace trace;
    [Tooltip("Göz yarıya kadar ağır ağır kapanır.")]
    [SerializeField] private float slowCloseSeconds = 0.9f;
    [SerializeField] private float slowCloseAmount = 0.55f;
    [Tooltip("Kapanmamak için son bir çaba: göz biraz aralanır.")]
    [SerializeField] private float struggleSeconds = 0.35f;
    [SerializeField] private float struggleAmount = 0.35f;
    [SerializeField] private float finalCloseSeconds = 0.9f;
    [SerializeField] private float lineFadeSeconds = 0.2f;
    [Header("Yeniden doğunca göz açılır")]
    [SerializeField] private float openCrackSeconds = 1f;
    [SerializeField] private float openCrackAmount = 0.7f;
    [SerializeField] private float flutterSeconds = 0.25f;
    [SerializeField] private float flutterAmount = 0.85f;
    [SerializeField] private float openFullSeconds = 1.2f;
    [SerializeField] private Color lineColor = new Color(0.22f, 0.88f, 0.54f, 1f);

    private void OnEnable() // ekran açılınca gözler ağır ağır kapanır, ardından monitör nabız atıp düz çizgiye geçer; yeniden doğmayı dinler
    {
        GameManager.OnRespawned += HandleRespawned;
        SetLineAlpha(0f);
        SetLidHeight(0f);
        StartCoroutine(CloseRoutine());
    }

    private void OnDisable() // aboneliği bırakır
    {
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void HandleRespawned() // yeniden doğunca çizgi kaybolur, gözler zorlanarak açılır
    {
        StopAllCoroutines();
        SetLineAlpha(0f);
        StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine() // gözler önce aralanır, bir kez zorlanıp kısılır, sonra tamamen açılır; sonra ekran kapanır
    {
        float fullHeight = ((RectTransform)transform).rect.height / 2f + 2f;

        yield return MoveLids(fullHeight, fullHeight * openCrackAmount, openCrackSeconds);
        yield return MoveLids(fullHeight * openCrackAmount, fullHeight * flutterAmount, flutterSeconds);
        yield return MoveLids(fullHeight * flutterAmount, 0f, openFullSeconds);
        gameObject.SetActive(false);
    }

    private IEnumerator CloseRoutine() // dünya donmuşken gerçek zamanla gözleri üç aşamada kapatır (ağır kapanma, aralanma, tam kapanma), çizgiyi belirtir
    {
        float fullHeight = ((RectTransform)transform).rect.height / 2f + 2f;

        yield return MoveLids(0f, fullHeight * slowCloseAmount, slowCloseSeconds);
        yield return MoveLids(fullHeight * slowCloseAmount, fullHeight * struggleAmount, struggleSeconds);
        yield return MoveLids(fullHeight * struggleAmount, fullHeight, finalCloseSeconds);

        for (float time = 0f; time < lineFadeSeconds; time += Time.unscaledDeltaTime)
        {
            SetLineAlpha(time / lineFadeSeconds);
            yield return null;
        }

        SetLineAlpha(1f);

        if (trace != null)
        {
            trace.Begin();
        }
    }

    private IEnumerator MoveLids(float from, float to, float seconds) // göz kapaklarını yumuşakça bir yükseklikten ötekine götürür
    {
        for (float time = 0f; time < seconds; time += Time.unscaledDeltaTime)
        {
            SetLidHeight(Mathf.SmoothStep(from, to, time / seconds));
            yield return null;
        }

        SetLidHeight(to);
    }

    private void SetLineAlpha(float alpha) // monitör çizgisinin saydamlığını ayarlar
    {
        if (trace == null)
        {
            return;
        }

        Color color = lineColor;
        color.a = alpha;
        trace.color = color;
    }

    private void SetLidHeight(float height) // iki göz kapağının yüksekliğini ayarlar
    {
        topLid.sizeDelta = new Vector2(0f, height);
        bottomLid.sizeDelta = new Vector2(0f, height);
    }
}

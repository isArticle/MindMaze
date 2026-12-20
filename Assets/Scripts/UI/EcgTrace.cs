using System;
using UnityEngine;
using UnityEngine.UI;

public class EcgTrace : MaskableGraphic
{
    public static event Action OnBegan;

    [Header("Zaman çizelgesi (saniye, Begin'den sonra)")]
    [SerializeField] private float[] beatTimes = { 0.2f, 0.7f };
    [SerializeField] private float[] beatStrengths = { 1f, 0.75f };

    [Header("Çizim")]
    [SerializeField] private int sampleCount = 700;
    [SerializeField] private float sweepSeconds = 2.4f;
    [SerializeField] private int gapSamples = 40;
    [SerializeField] private float heightUse = 0.45f;
    [SerializeField] private float lineWidth = 3f;
    [SerializeField] private float glowWidth = 9f;
    [SerializeField] private float glowAlpha = 0.25f;

    private float[] samples;
    private float cursor;
    private float elapsed;
    private bool running;

    protected override void OnEnable() // her açılışta çizimi sıfırlar
    {
        base.OnEnable();
        samples = new float[sampleCount];
        cursor = 0f;
        running = false;
    }

    public void Begin() // nabız çizelgesini başlatır
    {
        elapsed = 0f;
        cursor = 0f;
        System.Array.Clear(samples, 0, samples.Length);
        running = true;
        OnBegan?.Invoke();
    }

    private void Update() // gerçek zamanla çizelgeyi ilerletir, atış ve düz çizgi olaylarını yayar, çizgiyi soldan sağa süpürür
    {
        if (!running)
        {
            return;
        }

        float step = Time.unscaledDeltaTime;
        float stepsPerSecond = sampleCount / sweepSeconds;
        int count = Mathf.Max(1, Mathf.RoundToInt(stepsPerSecond * step));

        for (int i = 1; i <= count; i++)
        {
            float time = elapsed + step * i / count;
            samples[Mathf.FloorToInt(cursor) % sampleCount] = Wave(time);
            cursor = (cursor + 1f) % sampleCount;
        }

        elapsed += step;
        SetVerticesDirty();
    }

    private float Wave(float time) // o andaki atışların P-Q-R-S-T dalgalarının toplamı (düz çizgide sıfır)
    {
        float sum = 0f;

        for (int i = 0; i < beatTimes.Length; i++)
        {
            float local = time - beatTimes[i];
            float strength = i < beatStrengths.Length ? beatStrengths[i] : 1f;
            sum += strength * (Bump(local, 0.12f, -0.16f, 0.035f) + Bump(local, -0.15f, -0.04f, 0.012f) + Bump(local, 1f, 0f, 0.014f) + Bump(local, -0.25f, 0.04f, 0.014f) + Bump(local, 0.25f, 0.28f, 0.06f));
        }

        return sum;
    }

    private float Bump(float time, float height, float center, float width) // tek bir çan eğrisi dalgası
    {
        float distance = (time - center) / width;
        return height * Mathf.Exp(-distance * distance);
    }

    protected override void OnPopulateMesh(VertexHelper vertexHelper) // örnekleri iki katman (parıltı ve çekirdek) kalın çizgi olarak çizer, imlecin önündeki boşluğu çizmez
    {
        vertexHelper.Clear();

        if (samples == null || samples.Length < 2)
        {
            return;
        }

        Rect rect = GetPixelAdjustedRect();
        Color glow = color;
        glow.a *= glowAlpha;
        AddLayer(vertexHelper, rect, glowWidth, glow);
        AddLayer(vertexHelper, rect, lineWidth, color);
    }

    private void AddLayer(VertexHelper vertexHelper, Rect rect, float width, Color layerColor) // tüm örnekleri bağlayan şeridi bir kalınlıkta ekler
    {
        for (int i = 0; i < samples.Length - 1; i++)
        {
            if (InGap(i) || InGap(i + 1))
            {
                continue;
            }

            Vector2 from = PointOf(rect, i);
            Vector2 to = PointOf(rect, i + 1);
            AddSegment(vertexHelper, from, to, width, layerColor);
        }
    }

    private bool InGap(int index) // örnek, imlecin hemen önündeki silinmiş aralıkta mı
    {
        float ahead = (index - cursor + sampleCount) % sampleCount;
        return ahead < gapSamples;
    }

    private Vector2 PointOf(Rect rect, int index) // örneğin ekrandaki noktası
    {
        float x = rect.xMin + rect.width * index / (samples.Length - 1);
        float y = rect.center.y + samples[index] * rect.height * heightUse;
        return new Vector2(x, y);
    }

    private void AddSegment(VertexHelper vertexHelper, Vector2 from, Vector2 to, float width, Color segmentColor) // iki nokta arasına kalınlıklı dörtgen koyar
    {
        Vector2 direction = (to - from).normalized;
        Vector2 side = new Vector2(-direction.y, direction.x) * width / 2f;
        int start = vertexHelper.currentVertCount;
        vertexHelper.AddVert(from - side, segmentColor, Vector2.zero);
        vertexHelper.AddVert(from + side, segmentColor, Vector2.zero);
        vertexHelper.AddVert(to + side, segmentColor, Vector2.zero);
        vertexHelper.AddVert(to - side, segmentColor, Vector2.zero);
        vertexHelper.AddTriangle(start, start + 1, start + 2);
        vertexHelper.AddTriangle(start, start + 2, start + 3);
    }
}

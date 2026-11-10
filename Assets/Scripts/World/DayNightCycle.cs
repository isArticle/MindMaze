using System;
using UnityEngine;

public enum DayPhase { Day, Night }

public class DayNightCycle : MonoBehaviour
{
    public static event Action<int, int> OnTimeChanged;
    public static event Action<DayPhase> OnPhaseChanged;
    public static event Action<int> OnNewDay;

    [SerializeField] private Light sun;
    [SerializeField] private float dayLengthSeconds = 240f;
    [SerializeField] private float startHour = 6f;
    [SerializeField] private float dayStartHour = 6f;
    [SerializeField] private float nightStartHour = 19f;
    [SerializeField] private float sunYaw = -30f;
    [Tooltip("X: saat (0-24), Y: güneş şiddeti")]
    [SerializeField] private AnimationCurve sunIntensity = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(5.5f, 0f), new Keyframe(7.5f, 1f),
        new Keyframe(17.5f, 1f), new Keyframe(19.5f, 0f), new Keyframe(24f, 0f));
    [Tooltip("X: saat (0-24), Y: ortam ışığı şiddeti")]
    [SerializeField] private AnimationCurve ambientIntensity = new AnimationCurve(
        new Keyframe(0f, 0.05f), new Keyframe(5.5f, 0.05f), new Keyframe(7.5f, 1f),
        new Keyframe(17.5f, 1f), new Keyframe(19.5f, 0.05f), new Keyframe(24f, 0.05f));

    private const float HoursPerDay = 24f;

    private float currentHour;
    private int dayNumber = 1;
    private int lastTotalMinutes = -1;
    private DayPhase phase;

    private void Awake() // saati başlatır, güneşi gökyüzüne bağlar
    {
        currentHour = startHour;
        phase = CalculatePhase();
        RenderSettings.sun = sun;
    }

    private void Start() // başlangıç gününü, evresini ve saatini bildirir
    {
        OnNewDay?.Invoke(dayNumber);
        OnPhaseChanged?.Invoke(phase);
        UpdateLighting();
        CheckMinuteChanged();
    }

    private void Update() // oyun içi zamanı ilerletir
    {
        currentHour += HoursPerDay / dayLengthSeconds * Time.deltaTime;
        currentHour %= HoursPerDay;

        CheckPhaseChanged();
        UpdateLighting();
        CheckMinuteChanged();
    }

    private void UpdateLighting() // güneşin açısı ve ışık şiddetleri buradan değişiyor
    {
        sun.transform.rotation = Quaternion.Euler(CalculateSunAngle(), sunYaw, 0f);
        sun.intensity = sunIntensity.Evaluate(currentHour);
        RenderSettings.ambientIntensity = ambientIntensity.Evaluate(currentHour);
    }

    private float CalculateSunAngle() // saate göre güneşin açısını hesaplar
    {
        if (phase == DayPhase.Day)
        {
            return Mathf.InverseLerp(dayStartHour, nightStartHour, currentHour) * 180f;
        }

        float nightLength = HoursPerDay - (nightStartHour - dayStartHour);
        float hoursIntoNight = (currentHour - nightStartHour + HoursPerDay) % HoursPerDay;
        return 180f + hoursIntoNight / nightLength * 180f;
    }

    private void CheckMinuteChanged() // dakika değişince saati bildirir, ortam ışığını yeniler
    {
        int totalMinutes = Mathf.FloorToInt(currentHour * 60f);

        if (totalMinutes == lastTotalMinutes)
        {
            return;
        }

        lastTotalMinutes = totalMinutes;
        DynamicGI.UpdateEnvironment();
        OnTimeChanged?.Invoke(totalMinutes / 60, totalMinutes % 60);
    }

    private void CheckPhaseChanged() // gece/gündüz geçişini ve yeni günü bildirir
    {
        DayPhase newPhase = CalculatePhase();

        if (newPhase == phase)
        {
            return;
        }

        phase = newPhase;

        if (phase == DayPhase.Day)
        {
            dayNumber++;
            OnNewDay?.Invoke(dayNumber);
        }

        OnPhaseChanged?.Invoke(phase);
    }

    private DayPhase CalculatePhase() // saatin gündüz mü gece mi olduğunu verir
    {
        bool isDay = currentHour >= dayStartHour && currentHour < nightStartHour;
        return isDay ? DayPhase.Day : DayPhase.Night;
    }
}

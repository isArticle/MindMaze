using TMPro;
using UnityEngine;

public class ClockUI : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private int day = 1;
    private int hour;
    private int minute;

    private void OnEnable() // saat event'lerine abone olur
    {
        DayNightCycle.OnNewDay += HandleNewDay;
        DayNightCycle.OnTimeChanged += HandleTimeChanged;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        DayNightCycle.OnNewDay -= HandleNewDay;
        DayNightCycle.OnTimeChanged -= HandleTimeChanged;
    }

    private void HandleNewDay(int newDay) // gün sayısını günceller
    {
        day = newDay;
        Refresh();
    }

    private void HandleTimeChanged(int newHour, int newMinute) // saati ve dakikayı günceller
    {
        hour = newHour;
        minute = newMinute;
        Refresh();
    }

    private void Refresh() // saat yazısı buradan değişiyor
    {
        label.text = $"Gün {day} · {hour:00}:{minute:00}";
    }
}

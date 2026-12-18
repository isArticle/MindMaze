using System;
using UnityEngine;

public class RunTimer : MonoBehaviour
{
    private float elapsed;
    private bool isFinished;

    public static event Action<float> OnRunFinished;

    public static string Format(float seconds) // saniyeyi dakika:saniye yazısına çevirir
    {
        int total = Mathf.FloorToInt(seconds);
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    private void OnEnable() // oyun sonunu dinler
    {
        GameManager.OnGameOver += HandleGameOver;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        GameManager.OnGameOver -= HandleGameOver;
    }

    private void Update() // oyun sürerken süreyi sayar (oyun durunca zaman da durur)
    {
        if (!isFinished)
        {
            elapsed += Time.deltaTime;
        }
    }

    private void HandleGameOver(bool won) // kazanılınca süreyi durdurup bildirir
    {
        if (won)
        {
            isFinished = true;
            OnRunFinished?.Invoke(elapsed);
        }
    }
}

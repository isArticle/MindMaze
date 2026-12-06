using System;
using UnityEngine;

public class RunTimer : MonoBehaviour
{
    private const string BestTimeKey = "bestTime";

    private float elapsed;
    private bool isFinished;

    public static event Action<float, float, bool> OnRunFinished;

    public float Elapsed => elapsed;

    public static float BestTime => PlayerPrefs.GetFloat(BestTimeKey, 0f); // kayıtlı en iyi süre, yoksa 0

    public static void ResetBest() // kayıtlı en iyi süreyi siler
    {
        PlayerPrefs.DeleteKey(BestTimeKey);
    }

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

    private void HandleGameOver(bool won) // kazanılınca süreyi en iyi süreyle karşılaştırıp kaydeder ve bildirir
    {
        if (!won)
        {
            return;
        }

        isFinished = true;
        float best = BestTime;
        bool isNewBest = best <= 0f || elapsed < best;

        if (isNewBest)
        {
            best = elapsed;
            PlayerPrefs.SetFloat(BestTimeKey, best);
        }

        OnRunFinished?.Invoke(elapsed, best, isNewBest);
    }
}

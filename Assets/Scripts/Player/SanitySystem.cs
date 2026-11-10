using System;
using System.Collections;
using UnityEngine;

public class SanitySystem : MonoBehaviour
{
    public static event Action<float, float> OnSanityChanged;

    [SerializeField] private float max = 100f;
    [SerializeField] private float checkInterval = 0.25f;
    [SerializeField] private float regenInLight = 5f;
    [SerializeField] private float drainPerSecondDay = 1f;
    [SerializeField] private float drainPerSecondNight = 3f;

    private float current;
    private float ceiling;
    private DayPhase phase = DayPhase.Day;

    private void Awake() // akıl sağlığını doldurur
    {
        current = max;
        ceiling = max;
    }

    private void OnEnable() // gece/gündüz event'ine abone olur, kontrol döngüsünü başlatır
    {
        DayNightCycle.OnPhaseChanged += HandlePhaseChanged;
        StartCoroutine(CheckRoutine());
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        DayNightCycle.OnPhaseChanged -= HandlePhaseChanged;
    }

    private void Start() // başlangıç değerini bildirir
    {
        OnSanityChanged?.Invoke(current, max);
    }

    private void HandlePhaseChanged(DayPhase newPhase) // gece mi gündüz mü olduğunu kaydeder
    {
        phase = newPhase;
    }

    private IEnumerator CheckRoutine() // belirli aralıklarla akıl sağlığını günceller
    {
        WaitForSeconds wait = new WaitForSeconds(checkInterval);

        while (true)
        {
            yield return wait;
            UpdateSanity(checkInterval);
        }
    }

    private void UpdateSanity(float elapsed) // akıl sağlığını değiştirip bildirir
    {
        float previous = current;

        current = Mathf.Clamp(current + CurrentRate() * elapsed, 0f, ceiling);

        if (current != previous)
        {
            OnSanityChanged?.Invoke(current, max);
        }
    }

    private float CurrentRate() // ışık durumuna göre artış/azalış hızını verir
    {
        Vector3 position = transform.position;

        if (LightSource.IsPointInRestoringLight(position))
        {
            return regenInLight;
        }

        if (LightSource.IsPointLit(position))
        {
            return 0f;
        }

        return -CurrentDrain();
    }

    private float CurrentDrain() // gece/gündüze göre düşüş hızını verir
    {
        return phase == DayPhase.Night ? drainPerSecondNight : drainPerSecondDay;
    }
}

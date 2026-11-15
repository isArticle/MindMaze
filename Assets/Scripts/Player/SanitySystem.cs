using System;
using System.Collections;
using UnityEngine;

public class SanitySystem : MonoBehaviour
{
    public static event Action<float, float> OnSanityChanged;

    [SerializeField] private float max = 100f;
    [SerializeField] private float checkInterval = 0.25f;
    [SerializeField] private float regenInLight = 5f;
    [SerializeField] private float drainPerSecond = 1.5f;

    private float current;
    private float ceiling;

    private void Awake() // akıl sağlığını doldurur, tavanı maks'a eşitler
    {
        current = max;
        ceiling = max;
    }

    private void OnEnable() // kontrol döngüsünü başlatır
    {
        StartCoroutine(CheckRoutine());
    }

    private void Start() // başlangıç değerini bildirir
    {
        OnSanityChanged?.Invoke(current, max);
    }

    public void Restore(float amount) // akıl sağlığını tavanı aşmadan artırıp bildirir (hap)
    {
        current = Mathf.Min(current + amount, ceiling);
        OnSanityChanged?.Invoke(current, max);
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

        return -drainPerSecond;
    }
}

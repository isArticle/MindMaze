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
    [SerializeField] private float jumpscareLoss = 5f;
    [SerializeField] private Hands hands;
    [Tooltip("Elde mühür varken ışıksız yerdeki düşüş bu kadar katına çıkar.")]
    [SerializeField] private float sealDrainMultiplier = 2f;

    private float current;
    private float ceiling;
    private bool isCollapsed;

    public float Ratio => current / max;
    public bool IsCollapsed => isCollapsed;

    private void Awake() // akıl sağlığını doldurur, tavanı maks'a eşitler
    {
        current = max;
        ceiling = max;
    }

    private void OnEnable() // kontrol döngüsünü başlatır, jumpscare event'ine abone olur
    {
        StartCoroutine(CheckRoutine());
        PhantomCreature.OnJumpscare += HandleJumpscare;
    }

    private void OnDisable() // event aboneliğini bırakır
    {
        PhantomCreature.OnJumpscare -= HandleJumpscare;
    }

    private void HandleJumpscare() // hayalet üstüne atılınca akıl sağlığı biraz düşer
    {
        current = Mathf.Max(0f, current - jumpscareLoss);
        OnSanityChanged?.Invoke(current, max);
    }

    private void Start() // başlangıç değerini bildirir
    {
        OnSanityChanged?.Invoke(current, max);
    }

    public void Collapse() // akıl sağlığı sıfıra düşer ve bir daha yükselmez (son mühür alınınca)
    {
        isCollapsed = true;
        current = 0f;
        OnSanityChanged?.Invoke(current, max);
    }

    public void Unlock() // çöküş kilidini açar (oyuncu ölüp base'de doğunca)
    {
        isCollapsed = false;
    }

    public void SetCurrent(float value) // akıl sağlığını doğrudan ayarlar (sunum modu, çöküşü de sıfırlar)
    {
        isCollapsed = false;
        current = Mathf.Clamp(value, 0f, ceiling);
        OnSanityChanged?.Invoke(current, max);
    }

    public void Restore(float amount) // akıl sağlığını tavanı aşmadan artırıp bildirir (hap); çöküşte işe yaramaz
    {
        if (isCollapsed)
        {
            return;
        }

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
        if (isCollapsed)
        {
            return;
        }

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

        return -drainPerSecond * DrainMultiplier();
    }

    private float DrainMultiplier() // elde mühür varsa düşüş katlanır
    {
        return hands != null && hands.HeldSeal() != null ? sealDrainMultiplier : 1f;
    }
}

using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float max = 100f;

    private float current;
    private bool isDead;
    private bool isInvincible;

    public bool IsInvincible => isInvincible;

    public event Action<float, float> OnHealthChanged;
    public event Action<float> OnDamaged;
    public event Action OnDied;

    private void Awake() // canı doldurur
    {
        current = max;
    }

    private void Start() // başlangıç canını HUD'a bildirir
    {
        OnHealthChanged?.Invoke(current, max);
    }

    public void SetInvincible(bool value) // ölümsüzlüğü açıp kapatır (sunum modu)
    {
        isInvincible = value;
    }

    public void TakeDamage(float amount) // hasar alır, can biterse ölümü bildirir
    {
        if (isDead || isInvincible || amount <= 0f)
        {
            return;
        }

        current = Mathf.Max(0f, current - amount);
        OnHealthChanged?.Invoke(current, max);
        OnDamaged?.Invoke(amount);

        if (current <= 0f)
        {
            isDead = true;
            OnDied?.Invoke();
        }
    }

    public void Revive() // ölümden sonra canı tamamen doldurup oyuncuyu yeniden canlandırır
    {
        isDead = false;
        current = max;
        OnHealthChanged?.Invoke(current, max);
    }

    public void Heal(float amount) // canı artırır
    {
        if (isDead || amount <= 0f)
        {
            return;
        }

        current = Mathf.Min(max, current + amount);
        OnHealthChanged?.Invoke(current, max);
    }
}

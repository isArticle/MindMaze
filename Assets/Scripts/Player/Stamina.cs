using System;
using UnityEngine;

public class Stamina : MonoBehaviour
{
    [SerializeField] private float max = 100f;
    [SerializeField] private float drainPerSecond = 20f;
    [SerializeField] private float regenPerSecond = 12f;
    [SerializeField] private float exhaustedRecoverAt = 30f;

    private float current;
    private bool isSprinting;
    private bool isExhausted;

    public event Action<float, float> OnStaminaChanged;
    public event Action OnExhausted;

    public bool CanSprint => !isExhausted && current > 0f;

    private void Awake() // enerjiyi doldurur
    {
        current = max;
    }

    private void Start() // başlangıç değerini HUD'a bildirir
    {
        OnStaminaChanged?.Invoke(current, max);
    }

    public void Refill() // enerjiyi doldurup tükenmişliği kaldırır (yeniden doğma)
    {
        current = max;
        isExhausted = false;
        OnStaminaChanged?.Invoke(current, max);
    }

    public void SetSprinting(bool sprinting) // oyuncunun koşup koşmadığını kaydeder
    {
        isSprinting = sprinting;
    }

    private void Update() // enerjiyi azaltır/doldurur, değişince bildirir
    {
        float previous = current;

        if (isSprinting)
        {
            Drain();
        }
        else
        {
            Regenerate();
        }

        if (current != previous)
        {
            OnStaminaChanged?.Invoke(current, max);
        }
    }

    private void Drain() // koşarken enerjiyi azaltır, biterse tükenir
    {
        current = Mathf.Max(0f, current - drainPerSecond * Time.deltaTime);

        if (current <= 0f && !isExhausted)
        {
            isExhausted = true;
            OnExhausted?.Invoke();
        }
    }

    private void Regenerate() // dinlenirken enerjiyi doldurur
    {
        current = Mathf.Min(max, current + regenPerSecond * Time.deltaTime);

        if (isExhausted && current >= exhaustedRecoverAt)
        {
            isExhausted = false;
        }
    }
}

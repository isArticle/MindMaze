using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MedkitUse : MonoBehaviour
{
    public static event Action OnUsed;

    [SerializeField] private Hands hands;
    [SerializeField] private Health health;
    [SerializeField] private ItemData kitItem;
    [SerializeField] private InputActionReference leftHandAction;
    [SerializeField] private InputActionReference rightHandAction;
    [SerializeField] private float healAmount = 50f;

    private bool isHidden;

    private void OnEnable() // sol ve sağ tık tuşlarını açar, saklanmayı dinler
    {
        leftHandAction.action.Enable();
        rightHandAction.action.Enable();
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
    }

    private void OnDisable() // tuşları kapatır, dinlemeyi bırakır
    {
        leftHandAction.action.Disable();
        rightHandAction.action.Disable();
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
    }

    private void HandleHidingChanged(HidingSpot spot) // dolabın içindeyken kutu kullanılamaz
    {
        isHidden = spot != null;
    }

    private void Update() // sağlık kutusu tutan elin tıkını bekler
    {
        if (InputGate.IsBlocked || isHidden)
        {
            return;
        }

        TryUse(Hand.Right, rightHandAction);
        TryUse(Hand.Left, leftHandAction);
    }

    private void TryUse(Hand hand, InputActionReference click) // o elde kutu varken tıklanınca canı doldurur, kutu biter
    {
        if (!click.action.WasPressedThisFrame() || hands.Get(hand) != kitItem)
        {
            return;
        }

        hands.Clear(hand);
        health.Heal(healAmount);
        OnUsed?.Invoke();
    }
}

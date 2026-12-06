using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PillUse : MonoBehaviour
{
    public static event Action<float> OnHoldProgressChanged;
    public static event Action OnPillConsumed;
    public static event Action<Hand, float> OnHandHoldProgress;

    [SerializeField] private Hands hands;
    [SerializeField] private SanitySystem sanity;
    [SerializeField] private ItemData pillItem;
    [SerializeField] private InputActionReference leftHandAction;
    [SerializeField] private InputActionReference rightHandAction;
    [SerializeField] private float holdDuration = 0.5f;
    [SerializeField] private float sanityAmount = 25f;

    private Hand? holdingHand;
    private float holdTimer;

    private void OnEnable() // sol ve sağ tık tuşlarını açar
    {
        leftHandAction.action.Enable();
        rightHandAction.action.Enable();
    }

    private void OnDisable() // sol ve sağ tık tuşlarını kapatır
    {
        leftHandAction.action.Disable();
        rightHandAction.action.Disable();
    }

    private void Update() // hap tutan elin tıkı basılı tutuldukça çemberi doldurur, dolunca hapı içer
    {
        if (PauseMenu.IsPaused)
        {
            return;
        }

        Hand? hand = PressedPillHand();

        if (hand == null || hand != holdingHand)
        {
            ResetHold();
            holdingHand = hand;
            return;
        }

        holdTimer += Time.deltaTime;
        OnHoldProgressChanged?.Invoke(holdTimer / holdDuration);
        OnHandHoldProgress?.Invoke(hand.Value, holdTimer / holdDuration);

        if (holdTimer >= holdDuration)
        {
            Consume(hand.Value);
            ResetHold();
        }
    }

    private Hand? PressedPillHand() // tıkı basılı ve elinde hap olan eli verir, yoksa null
    {
        if (rightHandAction.action.IsPressed() && hands.Get(Hand.Right) == pillItem)
        {
            return Hand.Right;
        }

        if (leftHandAction.action.IsPressed() && hands.Get(Hand.Left) == pillItem)
        {
            return Hand.Left;
        }

        return null;
    }

    private void Consume(Hand hand) // hapı elden siler, akıl sağlığını artırır
    {
        hands.Clear(hand);
        sanity.Restore(sanityAmount);
        OnPillConsumed?.Invoke();
    }

    private void ResetHold() // basılı tutma çemberini sıfırlar
    {
        if (holdTimer > 0f)
        {
            OnHoldProgressChanged?.Invoke(0f);
            OnHandHoldProgress?.Invoke(holdingHand.Value, 0f);
        }

        holdTimer = 0f;
    }
}

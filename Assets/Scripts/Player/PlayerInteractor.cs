using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerInteractor : MonoBehaviour
{
    public static event Action<string> OnPromptChanged;
    public static event Action<float> OnHoldProgressChanged;
    public static event Action<Component> OnTargetChanged;

    [SerializeField] private Hands hands;
    [FormerlySerializedAs("interactAction")]
    [SerializeField] private InputActionReference rightHandAction;
    [SerializeField] private InputActionReference leftHandAction;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float reach = 3f;
    [SerializeField] private float holdDuration = 0.5f;
    [SerializeField] private LayerMask interactMask = ~0;

    private Collider lastCollider;
    private IInteractable target;
    private string lastPrompt;
    private float holdTimer;
    private bool waitForRelease;
    private bool isHidden;
    private bool isGameOver;
    private bool isReading;
    private Hand? holdingHand;

    private void OnEnable() // E ve Q tuşlarını açar, saklanmayı dinler
    {
        rightHandAction.action.Enable();
        leftHandAction.action.Enable();
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        GameManager.OnGameOver += HandleGameOver;
        GameManager.OnRespawned += HandleRespawned;
        NotePanel.OnReadingChanged += HandleReadingChanged;
    }

    private void OnDisable() // E ve Q tuşlarını kapatır, aboneliği bırakır
    {
        rightHandAction.action.Disable();
        leftHandAction.action.Disable();
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
        GameManager.OnGameOver -= HandleGameOver;
        GameManager.OnRespawned -= HandleRespawned;
        NotePanel.OnReadingChanged -= HandleReadingChanged;
    }

    private void Update() // hedefi bulur, yazıyı ve girdiyi işler
    {
        if (isGameOver || isReading || PauseMenu.IsPaused)
        {
            return;
        }

        FindTarget();
        UpdatePrompt();
        HandleInput();
    }

    private void HandleGameOver(bool won) // oyun bitince etkileşimi kapatır, yazıyı ve çemberi temizler
    {
        isGameOver = true;
        ResetHold();
        lastPrompt = string.Empty;
        OnPromptChanged?.Invoke(lastPrompt);
        OnTargetChanged?.Invoke(null);
    }

    private void HandleRespawned() // yeniden doğunca etkileşim tekrar açılır
    {
        isGameOver = false;
        lastCollider = null;
    }

    private void HandleReadingChanged(bool reading) // not okunurken etkileşim durur, kapanınca basılı tuş yeni etkileşim sayılmaz
    {
        isReading = reading;
        ResetHold();
        lastCollider = null;
        waitForRelease = PressedHand() != null;

        if (reading)
        {
            target = null;
            lastPrompt = string.Empty;
            OnPromptChanged?.Invoke(lastPrompt);
            OnTargetChanged?.Invoke(null);
        }
    }

    private void HandleHidingChanged(HidingSpot spot) // saklanırken tek hedef içinde durulan dolaptır
    {
        isHidden = spot != null;
        target = spot;
        lastCollider = null;
        ResetHold();
        OnTargetChanged?.Invoke(null);
        waitForRelease = PressedHand() != null;
    }

    private void FindTarget() // kameradan raycast ile bakılan objeyi bulur
    {
        if (isHidden)
        {
            return;
        }

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit, reach, interactMask, QueryTriggerInteraction.Ignore);
        Collider hitCollider = hasHit ? hit.collider : null;

        if (ReferenceEquals(hitCollider, lastCollider))
        {
            return;
        }

        lastCollider = hitCollider;
        target = hitCollider != null ? hitCollider.GetComponentInParent<IInteractable>() : null;
        ResetHold();
        OnTargetChanged?.Invoke(target as Component);

        waitForRelease = PressedHand() != null;
    }

    private void UpdatePrompt() // ekrandaki etkileşim yazısını günceller
    {
        string prompt = target != null ? target.GetPrompt(hands) : string.Empty;

        if (prompt != lastPrompt)
        {
            lastPrompt = prompt;
            OnPromptChanged?.Invoke(prompt);
        }
    }

    private Hand? PressedHand() // basılı tutulan elin tuşunu verir, ikisi de basılı değilse null
    {
        if (rightHandAction.action.IsPressed())
        {
            return Hand.Right;
        }

        if (leftHandAction.action.IsPressed())
        {
            return Hand.Left;
        }

        return null;
    }

    private void HandleInput() // E/Q'ya basmayı ve basılı tutmayı işler
    {
        Hand? hand = PressedHand();

        if (hand == null)
        {
            waitForRelease = false;
            ResetHold();
            return;
        }

        if (waitForRelease)
        {
            return;
        }

        if (target == null)
        {
            waitForRelease = true;
            return;
        }

        if (hand != holdingHand)
        {
            ResetHold();
            holdingHand = hand;
        }

        if (!target.RequiresHold(hand.Value, hands))
        {
            Complete(hand.Value);
            return;
        }

        holdTimer += Time.deltaTime;
        OnHoldProgressChanged?.Invoke(holdTimer / holdDuration);

        if (holdTimer >= holdDuration)
        {
            Complete(hand.Value);
        }
    }

    private void Complete(Hand hand) // etkileşimi o elle tamamlar, tuş bırakılana kadar bekler
    {
        target.Interact(hand, hands);
        waitForRelease = true;
        ResetHold();
    }

    private void ResetHold() // basılı tutma çemberini sıfırlar
    {
        if (holdTimer > 0f)
        {
            OnHoldProgressChanged?.Invoke(0f);
        }

        holdTimer = 0f;
    }
}

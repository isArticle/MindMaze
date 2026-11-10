using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Inventory))]
public class PlayerInteractor : MonoBehaviour
{
    public static event Action<string> OnPromptChanged;
    public static event Action<float> OnHoldProgressChanged;

    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float reach = 3f;
    [SerializeField] private float holdDuration = 0.5f;
    [SerializeField] private LayerMask interactMask = ~0;

    private Inventory inventory;
    private Collider lastCollider;
    private IInteractable target;
    private string lastPrompt;
    private float holdTimer;
    private bool waitForRelease;

    public Inventory Inventory => inventory;

    private void Awake() // envanteri alır
    {
        inventory = GetComponent<Inventory>();
    }

    private void OnEnable() // E tuşunu açar
    {
        interactAction.action.Enable();
    }

    private void Update() // hedefi bulur, yazıyı ve girdiyi işler
    {
        FindTarget();
        UpdatePrompt();
        HandleInput();
    }

    private void FindTarget() // kameradan raycast ile bakılan objeyi bulur
    {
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

        waitForRelease = interactAction.action.IsPressed();
    }

    private void UpdatePrompt() // ekrandaki etkileşim yazısını günceller
    {
        string prompt = target != null ? target.GetPrompt(this) : string.Empty;

        if (prompt != lastPrompt)
        {
            lastPrompt = prompt;
            OnPromptChanged?.Invoke(prompt);
        }
    }

    private void HandleInput() // E'ye basmayı ve basılı tutmayı işler
    {
        InputAction action = interactAction.action;

        if (!action.IsPressed())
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

        if (!target.RequiresHold(this))
        {
            Complete();
            return;
        }

        holdTimer += Time.deltaTime;
        OnHoldProgressChanged?.Invoke(holdTimer / holdDuration);

        if (holdTimer >= holdDuration)
        {
            Complete();
        }
    }

    private void Complete() // etkileşimi tamamlar, E bırakılana kadar bekler
    {
        target.Interact(this);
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

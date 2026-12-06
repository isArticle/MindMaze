using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChalkUse : MonoBehaviour
{
    public static event Action<Vector3, Vector3, Vector3> OnMarkRequested;
    public static event Action<Vector3> OnDrawn;

    [SerializeField] private Hands hands;
    [SerializeField] private ItemData chalkItem;
    [SerializeField] private InputActionReference leftHandAction;
    [SerializeField] private InputActionReference rightHandAction;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float reach = 3f;
    [Tooltip("Normali bu değerden daha dikey olmayan yüzeyler duvar sayılır (0: tam dikey, 1: her yüzey).")]
    [SerializeField] private float maxVerticalNormal = 0.5f;
    [SerializeField] private LayerMask drawMask = ~0;

    private bool isGameOver;

    private void OnEnable() // sol ve sağ tık tuşlarını açar, oyun sonunu dinler
    {
        leftHandAction.action.Enable();
        rightHandAction.action.Enable();
        GameManager.OnGameOver += HandleGameOver;
        GameManager.OnRespawned += HandleRespawned;
    }

    private void OnDisable() // tuşları kapatır, aboneliği bırakır
    {
        leftHandAction.action.Disable();
        rightHandAction.action.Disable();
        GameManager.OnGameOver -= HandleGameOver;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void Update() // tebeşir tutan elin tıkı duvara iz bırakır
    {
        if (isGameOver || PauseMenu.IsPaused)
        {
            return;
        }

        if (leftHandAction.action.WasPressedThisFrame())
        {
            TryDraw(Hand.Left);
        }

        if (rightHandAction.action.WasPressedThisFrame())
        {
            TryDraw(Hand.Right);
        }
    }

    private void HandleGameOver(bool won) // oyun bitince çizilemez
    {
        isGameOver = true;
    }

    private void HandleRespawned() // yeniden doğunca çizim tekrar açılır
    {
        isGameOver = false;
    }

    private void TryDraw(Hand hand) // bakılan duvara iz çizer, tebeşirden bir kullanım düşer, biterse tebeşir elden silinir
    {
        if (hands.Get(hand) != chalkItem || !Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, reach, drawMask, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        bool isWall = Mathf.Abs(hit.normal.y) <= maxVerticalNormal;
        bool isOccupied = hit.collider.GetComponentInParent<IInteractable>() != null || hit.collider.GetComponentInParent<Creature>() != null;

        if (!isWall || isOccupied)
        {
            return;
        }

        Vector3 flatForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 along = Vector3.ProjectOnPlane(flatForward, hit.normal);
        OnMarkRequested?.Invoke(hit.point, hit.normal, along);
        OnDrawn?.Invoke(hit.point);

        float left = hands.GetDurability(hand) - 1f;

        if (left <= 0f)
        {
            hands.Clear(hand);
            return;
        }

        hands.SetDurability(hand, left);
    }
}

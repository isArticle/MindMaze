using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Stamina))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedVerticalSpeed = -2f;

    private CharacterController controller;
    private Stamina stamina;
    private float verticalSpeed;
    private bool movementEnabled = true;
    private bool isSprinting;

    private void Awake() // bileşenleri alır
    {
        controller = GetComponent<CharacterController>();
        stamina = GetComponent<Stamina>();
    }

    private void OnEnable() // hareket tuşlarını açar
    {
        moveAction.action.Enable();
        sprintAction.action.Enable();
    }

    public void SetMovementEnabled(bool enabled) // hareketi açıp kapatır
    {
        movementEnabled = enabled;
    }

    private void Update() // oyuncuyu her karede hareket ettirir
    {
        Vector3 horizontal = movementEnabled ? CalculateHorizontalVelocity() : Vector3.zero;

        if (!movementEnabled)
        {
            isSprinting = false;
        }

        stamina.SetSprinting(isSprinting);
        UpdateGravity();

        Vector3 velocity = horizontal + Vector3.up * verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
    }

    private Vector3 CalculateHorizontalVelocity() // WASD ve koşmaya göre yatay hızı hesaplar
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        direction = Vector3.ClampMagnitude(direction, 1f);

        bool isMoving = input.sqrMagnitude > 0f;
        bool wantsSprint = sprintAction.action.IsPressed() && isMoving;
        isSprinting = wantsSprint && stamina.CanSprint;

        float speed = isSprinting ? sprintSpeed : walkSpeed;
        return direction * speed;
    }

    private void UpdateGravity() // yerçekimini uygular, oyuncuyu yere yapıştırır
    {
        if (controller.isGrounded && verticalSpeed < 0f)
        {
            verticalSpeed = groundedVerticalSpeed;
            return;
        }

        verticalSpeed += gravity * Time.deltaTime;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private Stamina stamina;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float sprintSpeed = 6f;
    [Tooltip("Kalkış ve duruş ivmesi (m/sn²). Yön anında değişir, kayma olmaz.")]
    [SerializeField] private float acceleration = 10f;
    [Tooltip("Yürüyüşten koşuya ve koşudan yürüyüşe geçiş ivmesi (m/sn²); düşükse koşu yavaşça hızlanır.")]
    [SerializeField] private float sprintAcceleration = 3f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedVerticalSpeed = -2f;

    private const float SpeedTolerance = 0.01f;

    private Vector3 localDirection;
    private float currentSpeed;
    private float verticalSpeed;
    private bool movementEnabled = true;
    private bool isSprinting;

    public bool IsSprinting => isSprinting;

    private void OnEnable() // hareket tuşlarını açar
    {
        moveAction.action.Enable();
        sprintAction.action.Enable();
    }

    private void OnDisable() // hareket tuşlarını kapatır
    {
        moveAction.action.Disable();
        sprintAction.action.Disable();
    }

    public void SetMovementEnabled(bool enabled) // hareketi açıp kapatır
    {
        movementEnabled = enabled;
    }

    public void Teleport(Vector3 position) // oyuncuyu kayma bırakmadan verilen noktaya taşır
    {
        currentSpeed = 0f;
        verticalSpeed = 0f;
        transform.position = position;
        Physics.SyncTransforms();
    }

    private void Update() // oyuncuyu her karede hareket ettirir
    {
        float targetSpeed = movementEnabled ? ReadInput() : 0f;

        if (!movementEnabled)
        {
            isSprinting = false;
        }

        float rate = AccelerationFor(targetSpeed) * Time.deltaTime;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate);

        stamina.SetSprinting(isSprinting);
        UpdateGravity();

        Vector3 moveDirection = transform.TransformDirection(localDirection);
        Vector3 velocity = moveDirection * currentSpeed + Vector3.up * verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
    }

    private float ReadInput() // WASD'den yönü (oyuncuya göre) anında alır, ulaşılmak istenen hızı verir; tuş bırakılınca son yön korunur ki yavaşça durulsun
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        bool isMoving = input.sqrMagnitude > 0f;
        bool wantsSprint = sprintAction.action.IsPressed() && isMoving;
        isSprinting = wantsSprint && stamina.CanSprint;

        if (!isMoving)
        {
            return 0f;
        }

        Vector3 direction = new Vector3(input.x, 0f, input.y);
        float inputStrength = Mathf.Clamp01(direction.magnitude);
        localDirection = direction.normalized;

        float speed = isSprinting ? sprintSpeed : walkSpeed;
        return speed * inputStrength;
    }

    private float AccelerationFor(float targetSpeed) // yürüme ile koşma arasındaki geçişte yavaş, kalkış/duruşta normal ivme verir
    {
        bool aboveWalk = targetSpeed > walkSpeed + SpeedTolerance;
        bool slowingFromSprint = currentSpeed > walkSpeed + SpeedTolerance && targetSpeed >= walkSpeed - SpeedTolerance;

        if (aboveWalk || slowingFromSprint)
        {
            return sprintAcceleration;
        }

        return acceleration;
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

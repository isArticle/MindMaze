using System;
using UnityEngine;

public class HeadBob : MonoBehaviour
{
    public event Action OnStep;

    [SerializeField] private CharacterController controller;
    [SerializeField] private Transform bobCamera;
    [SerializeField] private float moveThreshold = 0.5f;
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float blendSpeed = 6f;

    [Header("Yürüyüş: yavaş, ağır, temkinli")]
    [SerializeField] private float walkStepDistance = 2.4f;
    [SerializeField] private float walkBobHeight = 0.02f;
    [SerializeField] private float walkSwayWidth = 0.005f;
    [SerializeField] private float walkRoll = 0.2f;
    [SerializeField] private float walkLean = 1f;
    [SerializeField] private float walkIrregularity = 0.05f;

    [Header("Koşu: panik, düzensiz")]
    [SerializeField] private float runStepDistance = 2f;
    [SerializeField] private float runBobHeight = 0.04f;
    [SerializeField] private float runSwayWidth = 0.012f;
    [SerializeField] private float runRoll = 0.6f;
    [SerializeField] private float runLean = 2f;
    [SerializeField] private float runIrregularity = 0.2f;

    private Vector3 restPosition;
    private float phase;
    private float weight;
    private float jitter = 1f;
    private float targetJitter = 1f;
    private float lean;

    private void Awake() // kafanın durgun konumunu kaydeder
    {
        restPosition = transform.localPosition;
    }

    private void Update() // yürünen yola göre adım dalgasını ilerletir, kafayı sallar, yatırır ve öne eğer
    {
        Vector3 velocity = HorizontalVelocity();
        float speed = velocity.magnitude;
        bool isMoving = speed >= moveThreshold;
        float run = Mathf.InverseLerp(walkSpeed, runSpeed, speed);

        weight = Mathf.MoveTowards(weight, isMoving ? 1f : 0f, blendSpeed * Time.deltaTime);
        jitter = Mathf.Lerp(jitter, targetJitter, blendSpeed * Time.deltaTime);

        if (isMoving)
        {
            AdvancePhase(speed, run);
        }
        else if (weight <= 0f)
        {
            phase = 0f;
        }

        UpdateLean(velocity, run, isMoving);
        ApplyBob(run);
    }

    private void UpdateLean(Vector3 velocity, float run, bool isMoving) // ileri giderken öne, geri giderken arkaya yumuşakça eğilir, yana giderken eğilmez
    {
        float forwardness = 0f;

        if (isMoving)
        {
            Vector3 local = controller.transform.InverseTransformDirection(velocity);
            forwardness = local.z / velocity.magnitude;
        }

        float target = Mathf.Lerp(walkLean, runLean, run) * forwardness;
        lean = Mathf.Lerp(lean, target, blendSpeed * Time.deltaTime);
    }

    private void AdvancePhase(float speed, float run) // her adım dalganın yarım turu; ayak yere bastığı an adım event'i yayar
    {
        float stepDistance = Mathf.Lerp(walkStepDistance, runStepDistance, run);
        float previousStep = StepIndex(phase);
        phase += speed * Time.deltaTime / stepDistance * Mathf.PI;

        if (StepIndex(phase) > previousStep)
        {
            OnStep?.Invoke();
            PickNextJitter(run);
        }
    }

    private void PickNextJitter(float run) // bir sonraki adımın ne kadar sert olacağını rastgele seçer, koşarken daha düzensiz
    {
        float irregularity = Mathf.Lerp(walkIrregularity, runIrregularity, run);
        targetJitter = 1f + UnityEngine.Random.Range(-irregularity, irregularity);
    }

    private float StepIndex(float value) // dalganın kaçıncı en alt noktayı geçtiğini verir
    {
        return Mathf.Floor((value - Mathf.PI / 2f) / Mathf.PI);
    }

    private void ApplyBob(float run) // kafa her adımda aşağı-yukarı, iki adımda bir sağa-sola sallanıyor ve yatıyor; gidiş yönüne göre eğiliyor
    {
        float height = Mathf.Lerp(walkBobHeight, runBobHeight, run) * jitter;
        float width = Mathf.Lerp(walkSwayWidth, runSwayWidth, run);
        float roll = Mathf.Lerp(walkRoll, runRoll, run) * jitter;
        float sine = Mathf.Sin(phase);

        float effects = GameSettings.CameraEffects;
        Vector3 offset = new Vector3(width * sine, -height * sine * sine, 0f);
        transform.localPosition = restPosition + offset * weight * effects;
        bobCamera.localRotation = Quaternion.Euler(lean * effects, 0f, -roll * sine * weight * effects);
    }

    private Vector3 HorizontalVelocity() // oyuncunun yerdeki yatay hızını verir, havadaysa sıfır
    {
        if (!controller.isGrounded)
        {
            return Vector3.zero;
        }

        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        return velocity;
    }
}

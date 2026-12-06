using UnityEngine;
using UnityEngine.AI;

public class CreatureGait : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;

    [Header("Hız aralığı")]
    [Tooltip("Bu hızda ve altında yürüyor görünür (devriye hızı).")]
    [SerializeField] private float walkSpeed = 2f;
    [Tooltip("Bu hızda ve üstünde tam koşuyor görünür (kovalama hızı).")]
    [SerializeField] private float runSpeed = 4f;
    [Tooltip("Duruş, yürüyüş ve koşu arasındaki geçiş hızı.")]
    [SerializeField] private float blendSpeed = 3f;

    [Header("Yürüyüş")]
    [SerializeField] private float walkStride = 1.4f;
    [SerializeField] private float walkBob = 0.04f;
    [SerializeField] private float walkLean = 3f;
    [SerializeField] private float walkSway = 2f;

    [Header("Koşu")]
    [SerializeField] private float runStride = 1.8f;
    [SerializeField] private float runBob = 0.15f;
    [SerializeField] private float runLean = 20f;
    [SerializeField] private float runSway = 6f;

    private Transform pivot;
    private Vector3 restPosition;
    private float moveBlend;
    private float runBlend;
    private float phase;

    public float RunBlend => runBlend;

    private void Awake() // görüntü parçalarını ayak hizasındaki bir dönme noktasının altına toplar (collider ve agent kökte kalır)
    {
        restPosition = Vector3.down * agent.baseOffset;
        pivot = new GameObject("GaitPivot").transform;
        pivot.SetParent(transform, false);
        pivot.localPosition = restPosition;

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

            if (child != pivot)
            {
                child.SetParent(pivot, true);
            }
        }
    }

    private void OnEnable() // havuzdan çıkınca duruşu sıfırlar
    {
        moveBlend = 0f;
        runBlend = 0f;
        phase = 0f;
        pivot.localPosition = restPosition;
        pivot.localRotation = Quaternion.identity;
    }

    private void Update() // agent'ın hızına göre yürüme ya da koşma görüntüsünü verir
    {
        float speed = agent.velocity.magnitude;
        float step = blendSpeed * Time.deltaTime;
        moveBlend = Mathf.MoveTowards(moveBlend, Mathf.Clamp01(speed / walkSpeed), step);
        runBlend = Mathf.MoveTowards(runBlend, Mathf.InverseLerp(walkSpeed, runSpeed, speed), step);

        float stride = Mathf.Lerp(walkStride, runStride, runBlend);
        phase = Mathf.Repeat(phase + speed / stride * Mathf.PI * Time.deltaTime, Mathf.PI * 2f);

        ApplyPose();
    }

    private void ApplyPose() // adım zıplamasını, öne eğilmeyi ve sağa sola yalpalamayı uygular
    {
        float bob = Mathf.Abs(Mathf.Sin(phase)) * Mathf.Lerp(walkBob, runBob, runBlend);
        float lean = Mathf.Lerp(walkLean, runLean, runBlend);
        float sway = Mathf.Sin(phase) * Mathf.Lerp(walkSway, runSway, runBlend);

        pivot.localPosition = restPosition + Vector3.up * (bob * moveBlend);
        pivot.localRotation = Quaternion.Euler(lean * moveBlend, 0f, sway * moveBlend);
    }
}

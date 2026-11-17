using System;
using UnityEngine;
using UnityEngine.AI;

public class Creature : MonoBehaviour
{
    public static event Action<Creature> OnKilled;
    public event Action OnAttacked;

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private float attackRange = 1.6f;
    [Tooltip("Bir vuruştan sonra tekrar vurabilmek için geçmesi gereken süre.")]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float retreatDistance = 10f;
    [SerializeField] private float retreatSafeTime = 1.5f;

    private Transform target;
    private IDamageable targetDamageable;
    private State currentState;
    private float nextAttackTime;

    public ChaseState ChaseState { get; private set; }
    public AttackState AttackState { get; private set; }
    public RetreatState RetreatState { get; private set; }

    public NavMeshAgent Agent => agent;
    public Transform Target => target;
    public float AttackRange => attackRange;
    public float RetreatDistance => retreatDistance;
    public float RetreatSafeTime => retreatSafeTime;
    public bool IsInLight => LightSource.IsPointLit(transform.position);
    public float DistanceToTarget => Vector3.Distance(transform.position, target.position);
    public bool HasReachedDestination => !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    public bool IsBlockedFromTarget => HasReachedDestination && agent.pathStatus == NavMeshPathStatus.PathPartial;

    private void Awake() // üç state'i bir kez oluşturur
    {
        ChaseState = new ChaseState();
        AttackState = new AttackState();
        RetreatState = new RetreatState();
    }

    public void Activate(Transform newTarget, IDamageable damageable, float speed) // havuzdan çıkan yaratığı oyuncuya kilitler ve kovalamaya başlatır
    {
        target = newTarget;
        targetDamageable = damageable;
        agent.Warp(transform.position);
        agent.ResetPath();
        SetSpeed(speed);
        nextAttackTime = 0f;
        ChangeState(ChaseState);
    }

    public void TryAttack() // bekleme süresi dolduysa oyuncuya hasar verir ve süreyi yeniden başlatır
    {
        if (Time.time < nextAttackTime)
        {
            return;
        }

        targetDamageable.TakeDamage(attackDamage);
        OnAttacked?.Invoke();
        nextAttackTime = Time.time + attackCooldown;
    }

    public void Kill() // yaratığın öldüğünü bildirir, spawner dumanla havuza geri alır
    {
        OnKilled?.Invoke(this);
    }

    public void SetSpeed(float speed) // yaratığın yürüme hızı buradan değişiyor
    {
        agent.speed = speed;
    }

    public void ChangeState(State nextState) // yeni state'e geçer
    {
        currentState = nextState;
        currentState.Enter(this);
    }

    public void FaceTarget() // yaratığı oyuncuya döndürür
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void Update() // aktif state'i her karede çalıştırır
    {
        currentState?.Tick(this);
    }

    private void OnDisable() // havuza dönerken state'i sıfırlar
    {
        currentState = null;
    }
}

using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Creature : MonoBehaviour
{
    [SerializeField] private float spawnDuration = 0.8f;
    [SerializeField] private float attackRange = 1.6f;
    [SerializeField] private float attackInterval = 1.2f;
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float retreatDistance = 10f;
    [SerializeField] private float retreatSafeTime = 1.5f;

    private NavMeshAgent agent;
    private Transform target;
    private IDamageable targetDamageable;
    private State currentState;

    public SpawnState SpawnState { get; private set; }
    public ChaseState ChaseState { get; private set; }
    public AttackState AttackState { get; private set; }
    public RetreatState RetreatState { get; private set; }

    public NavMeshAgent Agent => agent;
    public Transform Target => target;
    public IDamageable TargetDamageable => targetDamageable;
    public float SpawnDuration => spawnDuration;
    public float AttackRange => attackRange;
    public float AttackInterval => attackInterval;
    public float AttackDamage => attackDamage;
    public float RetreatDistance => retreatDistance;
    public float RetreatSafeTime => retreatSafeTime;
    public bool IsInLight => LightSource.IsPointLit(transform.position);
    public float DistanceToTarget => Vector3.Distance(transform.position, target.position);
    public bool HasReachedDestination => !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;

    private void Awake() // agent'ı alır, dört state'i bir kez oluşturur
    {
        agent = GetComponent<NavMeshAgent>();
        SpawnState = new SpawnState(this);
        ChaseState = new ChaseState(this);
        AttackState = new AttackState(this);
        RetreatState = new RetreatState(this);
    }

    public void Activate(Transform newTarget, IDamageable damageable, float speed) // havuzdan çıkan yaratığı oyuncuya kilitler ve doğuş state'ine sokar
    {
        target = newTarget;
        targetDamageable = damageable;
        agent.Warp(transform.position);
        agent.ResetPath();
        SetSpeed(speed);
        ChangeState(SpawnState);
    }

    public void SetSpeed(float speed) // yaratığın yürüme hızı buradan değişiyor
    {
        agent.speed = speed;
    }

    public void ChangeState(State nextState) // eski state'ten çıkıp yenisine geçer
    {
        currentState?.Exit();
        currentState = nextState;
        currentState.Enter();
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
        currentState?.Tick();
    }

    private void OnDisable() // havuza dönerken state'i sıfırlar
    {
        currentState = null;
    }
}

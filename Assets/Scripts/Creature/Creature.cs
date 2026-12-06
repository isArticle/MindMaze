using System;
using UnityEngine;
using UnityEngine.AI;

public class Creature : MonoBehaviour
{
    public static event Action<Creature> OnKilled;
    public event Action OnAttacked;
    public event Action<State> OnStateChanged;

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private CreatureSenses senses;
    [Tooltip("Meşale ışınının çarptığı gövde collider'ı; oyuncu içinden geçebilir.")]
    [SerializeField] private Collider body;
    [SerializeField] private float attackRange = 1.6f;
    [Tooltip("Bir vuruştan sonra tekrar vurabilmek için geçmesi gereken süre.")]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float retreatDistance = 10f;
    [SerializeField] private float retreatSafeTime = 1.5f;

    [Header("Devriye")]
    [Tooltip("Devriye yürüyüşü; oyuncunun yürüme hızından (3.5) yavaş olmalı.")]
    [SerializeField] private float patrolSpeed = 2f;
    [Tooltip("Devriye noktaları oyuncunun etrafında bu aralıkta seçilir (avlanıyormuş gibi).")]
    [SerializeField] private float patrolMinRadius = 6f;
    [SerializeField] private float patrolMaxRadius = 20f;
    [SerializeField] private float patrolPause = 2f;

    [Header("Meşale ışığı")]
    [Tooltip("Kovalayan yaratık meşale ışığına bu kadar saniye dayanıp saldırabilir; kamp ateşine dayanamaz.")]
    [SerializeField] private float torchEndurance = 1.5f;

    [Header("Saklanan oyuncu")]
    [Tooltip("Son görüşten en fazla bu kadar sonra dolaba girildiyse girişi görmüş sayılır.")]
    [SerializeField] private float witnessMemory = 0.6f;
    [SerializeField] private float witnessRange = 12f;
    [Tooltip("Girişi görüp görmediği, dolabın önündeki noktanın bu kadar yukarısına bakılarak anlaşılır.")]
    [SerializeField] private float entryViewHeight = 0.8f;
    [Tooltip("Dolabın önüne bu kadar yaklaşınca açabilir.")]
    [SerializeField] private float openRange = 1.6f;
    [SerializeField] private float openDelay = 1.2f;
    [Tooltip("Görmediği bir saklanmada, son gördüğü yere vardıktan bu kadar sonra aramayı bırakır.")]
    [SerializeField] private float hiddenSearchTime = 2f;

    [Header("Kovalama, arama, araştırma")]
    [Tooltip("Oyuncuyu gözden kaybettikten sonra bu kadar saniye daha peşinden gider, sonra aramaya geçer.")]
    [SerializeField] private float loseSightTime = 2f;
    [SerializeField] private float searchSpeed = 3f;
    [SerializeField] private float searchDuration = 10f;
    [SerializeField] private float searchRadius = 6f;
    [SerializeField] private float lookAroundTime = 1.5f;
    [Tooltip("Rastgele nokta seçerken NavMesh'te bu kadar uzağa bakılır.")]
    [SerializeField] private float pointSampleRange = 4f;

    private Transform target;
    private IDamageable targetDamageable;
    private State currentState;
    private float nextAttackTime;
    private float chaseSpeed;
    private Vector3 lastKnownPosition;
    private Vector3 noisePosition;
    private PlayerHiding targetHiding;
    private HidingSpot witnessedSpot;
    private float lastSeenTime;
    private float torchExposure;

    public PatrolState PatrolState { get; private set; }
    public ChaseState ChaseState { get; private set; }
    public SearchState SearchState { get; private set; }
    public InvestigateState InvestigateState { get; private set; }
    public AttackState AttackState { get; private set; }
    public RetreatState RetreatState { get; private set; }
    public FindHiderState FindHiderState { get; private set; }

    public NavMeshAgent Agent => agent;
    public Transform Target => target;
    public float RetreatDistance => retreatDistance;
    public float RetreatSafeTime => retreatSafeTime;
    public float PatrolSpeed => patrolSpeed;
    public float PatrolMinRadius => patrolMinRadius;
    public float PatrolMaxRadius => patrolMaxRadius;
    public float PatrolPause => patrolPause;
    public float ChaseSpeed => chaseSpeed;
    public float LoseSightTime => loseSightTime;
    public float SearchSpeed => searchSpeed;
    public float SearchDuration => searchDuration;
    public float SearchRadius => searchRadius;
    public float LookAroundTime => lookAroundTime;
    public float PointSampleRange => pointSampleRange;
    public Vector3 LastKnownPosition => lastKnownPosition;
    public Vector3 NoisePosition => noisePosition;
    public bool IsTargetHidden => targetHiding != null && targetHiding.IsHidden;
    public bool CanSeeTarget => !IsTargetHidden && senses.CanSee(target);
    public HidingSpot WitnessedSpot => witnessedSpot;
    public bool IsAtWitnessedSpot => FlatDistance(witnessedSpot.ExitPoint.position) <= openRange;
    public float OpenDelay => openDelay;
    public float HiddenSearchTime => hiddenSearchTime;
    public Vector3 PatrolCenter => IsTargetHidden ? transform.position : target.position;
    public bool IsInLight => LightSource.IsPointLit(transform.position);
    public bool FleesLight => LightSource.IsPointInRestoringLight(transform.position) || (IsInLight && !EnduresTorch);
    private bool IsHunting => currentState == ChaseState || currentState == AttackState;
    private bool EnduresTorch => currentState == FindHiderState || (IsHunting && torchExposure < torchEndurance);
    public float DistanceToTarget => Vector3.Distance(transform.position, target.position);
    public bool CanStrikeTarget => !IsTargetHidden && DistanceToTarget <= attackRange && senses.CanStrike(target);
    public bool HasReachedDestination => !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    public bool IsBlockedFromTarget => HasReachedDestination && agent.pathStatus == NavMeshPathStatus.PathPartial;

    private void Awake() // tüm state'leri bir kez oluşturur
    {
        PatrolState = new PatrolState();
        ChaseState = new ChaseState();
        SearchState = new SearchState();
        InvestigateState = new InvestigateState();
        AttackState = new AttackState();
        RetreatState = new RetreatState();
        FindHiderState = new FindHiderState();
    }

    private void OnEnable() // duyduğu gürültüleri ve oyuncunun saklanmasını dinler
    {
        senses.OnHeard += HandleHeard;
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
    }

    private void OnDisable() // havuza dönerken state'i sıfırlar, aboneliği bırakır
    {
        senses.OnHeard -= HandleHeard;
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
        currentState = null;
    }

    public void Activate(Transform newTarget, IDamageable damageable, float speed) // havuzdan çıkan yaratığı oyuncuya bağlar ve devriyeye başlatır
    {
        target = newTarget;
        targetDamageable = damageable;
        agent.Warp(transform.position);
        agent.ResetPath();
        chaseSpeed = speed;
        nextAttackTime = 0f;
        torchExposure = 0f;
        targetHiding = target.GetComponent<PlayerHiding>();
        PassThroughTarget();
        ChangeState(PatrolState);
    }

    private void PassThroughTarget() // oyuncu yaratığın içinden geçebilsin diye ikisinin çarpışmasını kapatır; havuzdan her çıkışta yenilenmesi gerekir
    {
        if (target.TryGetComponent(out CharacterController targetBody))
        {
            Physics.IgnoreCollision(body, targetBody);
        }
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

    public void SetSpeed(float speed) // kovalama hızı akıl sağlığı kademesinden buradan değişiyor; kovalıyorsa hemen uygulanır
    {
        chaseSpeed = speed;

        if (currentState == ChaseState || currentState == AttackState || currentState == FindHiderState)
        {
            agent.speed = speed;
        }
    }

    public void UseSpeed(float speed) // state'in istediği yürüme hızını uygular
    {
        agent.speed = speed;
    }

    public void RememberPosition(Vector3 position) // aramaya başlanacak son bilinen yeri ve zamanını kaydeder
    {
        lastKnownPosition = position;
        lastSeenTime = Time.time;
    }

    public void Hunt() // doğrudan kovalamaya başlatır (final kovalamacası)
    {
        ChangeState(ChaseState);
    }

    public void PullTargetOut() // dolabı açıp oyuncuyu dışarı çeker
    {
        targetHiding.Leave();
    }

    public void ChangeState(State nextState) // yeni state'e geçer ve değişimi bildirir (ses için)
    {
        currentState = nextState;
        currentState.Enter(this);
        OnStateChanged?.Invoke(nextState);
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

    private void HandleHeard(Vector3 position) // kovalamıyor ya da kaçmıyorsa sesin geldiği yere gider
    {
        bool busy = currentState == null || currentState == ChaseState || currentState == AttackState || currentState == RetreatState || currentState == FindHiderState;

        if (busy)
        {
            return;
        }

        noisePosition = position;
        ChangeState(InvestigateState);
    }

    private void HandleHidingChanged(HidingSpot spot) // peşindeyken dolaba girişi şu an görüyorsa oraya gider, görmüyorsa son gördüğü yerde arar
    {
        bool hunting = currentState == ChaseState || currentState == AttackState;

        if (spot == null || !hunting)
        {
            return;
        }

        bool seenRecently = Time.time - lastSeenTime <= witnessMemory;
        bool inRange = FlatDistance(spot.ExitPoint.position) <= witnessRange;
        bool sawEntering = seenRecently && inRange && senses.CanSeePoint(spot.ExitPoint.position + Vector3.up * entryViewHeight);

        if (!sawEntering)
        {
            ChangeState(SearchState);
            return;
        }

        witnessedSpot = spot;
        ChangeState(FindHiderState);
    }

    private float FlatDistance(Vector3 point) // yaratığın noktaya yatay uzaklığı
    {
        Vector3 offset = point - transform.position;
        offset.y = 0f;
        return offset.magnitude;
    }

    private void Update() // meşaleye dayanma süresini günceller, aktif state'i çalıştırır
    {
        UpdateTorchExposure();
        currentState?.Tick(this);
    }

    private void UpdateTorchExposure() // avlanırken ışıkta kaldıkça dayanma süresi tükenir, diğer zamanlarda geri dolar
    {
        float change = IsHunting && IsInLight ? Time.deltaTime : -Time.deltaTime;
        torchExposure = Mathf.Clamp(torchExposure + change, 0f, torchEndurance);
    }
}

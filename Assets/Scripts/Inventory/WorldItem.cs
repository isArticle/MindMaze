using System;
using System.Collections;
using UnityEngine;

public class WorldItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [Tooltip("{0} tuş, {1} eşyanın adı.")]
    [SerializeField] private string pickupFormat = "{0} - Pick up {1}";
    [Tooltip("{0} tuş, {1} eşyanın adı.")]
    [SerializeField] private string swapFormat = "Hold {0} - Swap for {1}";

    [Tooltip("Bırakılan eşyanın altında zemin en fazla bu kadar aşağıda aranır.")]
    [SerializeField] private float settleDistance = 3f;
    [Tooltip("Zemin ışını eşyanın ortasından bu kadar yukarıdan başlar (masa gibi yüzeylerin içine düşmesin).")]
    [SerializeField] private float settleLift = 1.2f;

    [Header("Fizik (atılan eşya)")]
    [SerializeField] private Rigidbody physicsBody;
    [Tooltip("Bu hızdan sert çarpınca gürültü çıkar.")]
    [SerializeField] private float impactSpeed = 1.5f;
    [SerializeField] private float noisePerSpeed = 3f;
    [SerializeField] private float maxNoiseRadius = 14f;
    [SerializeField] private float restSpeed = 0.25f;
    [SerializeField] private float maxFlightTime = 2.5f;
    [Tooltip("Fırlatılan eşya en az bu süre uçar; hız ölçümü bundan sonra başlar.")]
    [SerializeField] private float minFlightTime = 0.3f;

    private float durability;
    private Collider body;

    public static event Action<ItemData, Vector3> OnPickedUp;
    public static event Action<Vector3> OnImpact;

    public ItemData Item => item;

    private void Awake() // yerdeki eşya tam dayanıklılıkla başlar, collider'ını alır
    {
        durability = item.MaxDurability;
        body = GetComponentInChildren<Collider>();
    }

    private void Start() // sahnede duran eşyayı zemine oturtup duvarın içindeyse dışarı iter (fırlatılan eşyaya dokunmaz)
    {
        if (physicsBody != null && !physicsBody.isKinematic)
        {
            return;
        }

        Settle();
    }

    public void Toss(Vector3 velocity) // eşyayı fizikle fırlatır; durunca yine olduğu yerde kalır (alınabilir)
    {
        if (physicsBody == null)
        {
            return;
        }

        physicsBody.isKinematic = false;
        physicsBody.linearVelocity = velocity;
        StartCoroutine(WaitForRest());
    }

    private IEnumerator WaitForRest() // eşya neredeyse durana ya da süre dolana kadar bekleyip fiziği kapatır
    {
        float elapsed = 0f;

        while (elapsed < maxFlightTime && (elapsed < minFlightTime || physicsBody.linearVelocity.sqrMagnitude > restSpeed * restSpeed))
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        physicsBody.linearVelocity = Vector3.zero;
        physicsBody.angularVelocity = Vector3.zero;
        physicsBody.isKinematic = true;
    }

    private void OnCollisionEnter(Collision collision) // uçarken sert çarpınca yaratıkların duyacağı gürültü çıkarır
    {
        if (physicsBody == null || physicsBody.isKinematic)
        {
            return;
        }

        float speed = collision.relativeVelocity.magnitude;

        if (speed >= impactSpeed)
        {
            NoiseEmitter.Emit(transform.position, Mathf.Min(speed * noisePerSpeed, maxNoiseRadius));
            OnImpact?.Invoke(transform.position);
        }
    }

    public void Settle() // bırakılan eşyayı altındaki zemine oturtur
    {
        Physics.SyncTransforms();
        Bounds bounds = body.bounds;
        float floor = float.MinValue;

        Vector3 origin = bounds.center + Vector3.up * settleLift;

        foreach (RaycastHit hit in Physics.RaycastAll(origin, Vector3.down, settleLift + settleDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (CanRestOn(hit.collider))
            {
                floor = Mathf.Max(floor, hit.point.y);
            }
        }

        if (floor > float.MinValue)
        {
            transform.position += Vector3.up * (floor - bounds.min.y);
        }

        PushOutOfObstacles();
    }

    private void PushOutOfObstacles() // duvarın ya da zeminin içine giren eşyayı collider'ların dışına iter
    {
        Physics.SyncTransforms();
        Bounds bounds = body.bounds;
        Collider[] overlaps = Physics.OverlapBox(bounds.center, bounds.extents, Quaternion.identity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        foreach (Collider other in overlaps)
        {
            if (other == body || !CanRestOn(other))
            {
                continue;
            }

            bool inside = Physics.ComputePenetration(body, body.transform.position, body.transform.rotation, other, other.transform.position, other.transform.rotation, out Vector3 direction, out float distance);

            if (inside)
            {
                transform.position += direction * distance;
            }
        }
    }

    private static bool CanRestOn(Collider surface) // eşya başka eşyanın, yaratığın ya da oyuncunun üstüne oturmaz
    {
        bool isActor = surface.GetComponentInParent<Creature>() != null || surface.GetComponentInParent<CharacterController>() != null;
        return !isActor && surface.GetComponentInParent<WorldItem>() == null;
    }

    public void SetDurability(float value) // elden bırakılan eşyanın kalan dayanıklılığını saklar
    {
        durability = value;
    }

    public string GetPrompt(Hands hands) // boş el varsa "al", eller doluysa "takas" yazısını belirler
    {
        string emptyKeys = Hands.KeyLabel(hands.IsEmpty(Hand.Right), hands.IsEmpty(Hand.Left));

        if (emptyKeys != null)
        {
            return string.Format(pickupFormat, emptyKeys, item.DisplayName);
        }

        return string.Format(swapFormat, Hands.KeyLabel(true, true), item.DisplayName);
    }

    public bool RequiresHold(Hand hand, Hands hands) // o el doluysa takas için tuş basılı tutulur
    {
        return !hands.IsEmpty(hand);
    }

    public void Interact(Hand hand, Hands hands) // el boşsa eşyayı alır, doluysa eldekini buraya bırakıp takas eder
    {
        if (!hands.TryPut(hand, item, durability))
        {
            hands.Swap(hand, item, durability, transform.position);
        }

        OnPickedUp?.Invoke(item, transform.position);
        Destroy(gameObject);
    }
}

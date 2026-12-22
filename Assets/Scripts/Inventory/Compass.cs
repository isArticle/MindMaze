using UnityEngine;

public class Compass : MonoBehaviour, IHeldItem
{
    [SerializeField] private Transform needle;
    [SerializeField] private float turnSpeed = 6f;
    [SerializeField] private float idleSpinSpeed = 90f;

    [Header("Akıl sağlığı düşükken şaşma (oran 0-1)")]
    [SerializeField] private float jitterBelow = 0.6f;
    [SerializeField] private float maxJitter = 25f;
    [SerializeField] private float jitterSpeed = 3f;
    [SerializeField] private float confuseBelow = 0.15f;
    [SerializeField] private float confusedSpinSpeed = 400f;

    [Header("Model iğnesi")]
    [SerializeField] private string modelName = "Model";
    [SerializeField] private string modelNeedleName = "NeedlePivot";

    private Hands hands;
    private SanitySystem sanity;

    private void Awake() // modelde iğne pivotu varsa greybox iğne yerine onu döndürür
    {
        Transform model = transform.Find(modelName);
        Transform modelNeedle = model != null ? model.Find(modelNeedleName) : null;
        needle = modelNeedle != null ? modelNeedle : needle;
    }

    public void Bind(Hands owner, Hand heldIn) // pusulayı tutan oyuncuya bağlar; elde mühür var mı ve akıl sağlığı oradan okunur
    {
        hands = owner;
        sanity = owner.GetComponent<SanitySystem>();
        MirrorToHand(heldIn);
    }

    private void MirrorToHand(Hand heldIn) // prefab sağ el için ayarlı; sol elde yan kayma ve yatış yönünü aynalar (hep ekran kenarına doğru)
    {
        float side = heldIn == Hand.Left ? -1f : 1f;
        Vector3 position = transform.localPosition;
        position.x = Mathf.Abs(position.x) * side;
        transform.localPosition = position;

        Vector3 angles = transform.localEulerAngles;
        float yaw = Mathf.DeltaAngle(0f, angles.y);
        angles.y = Mathf.Abs(yaw) * side;
        transform.localEulerAngles = angles;
    }

    private void Update() // iğneyi o anki hedefe döndürür; akıl sağlığı düşükse titretir, çok düşükse çıldırtır (son mühür alınınca akıl sağlığı çöktüğü için iğne de çıldırır)
    {
        float ratio = sanity != null ? sanity.Ratio : 1f;
        CompassTarget target = CurrentTarget();

        if (ratio < confuseBelow || target == null)
        {
            float speed = ratio < confuseBelow ? confusedSpinSpeed * Mathf.PerlinNoise(Time.time, 0f) : idleSpinSpeed;
            needle.Rotate(Vector3.up, speed * Time.deltaTime, Space.Self);
            return;
        }

        float angle = TargetAngle(target) + Jitter(ratio);
        Quaternion goal = Quaternion.Euler(0f, angle, 0f);
        needle.localRotation = Quaternion.Slerp(needle.localRotation, goal, turnSpeed * Time.deltaTime);
    }

    private float TargetAngle(CompassTarget target) // hedefin pusula yüzeyine göre açısını verir
    {
        Vector3 direction = transform.InverseTransformDirection(target.transform.position - transform.position);
        return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
    }

    private float Jitter(float ratio) // akıl sağlığı eşiğin altına indikçe iğneye eklenen sapma
    {
        float strength = 1f - Mathf.Clamp01(ratio / jitterBelow);
        float noise = Mathf.PerlinNoise(Time.time * jitterSpeed, 0.5f) * 2f - 1f;
        return noise * maxJitter * strength;
    }

    private CompassTarget CurrentTarget() // elde mühür varsa onu kabul eden yuvayı, yoksa en yakın mührü; hiçbiri kalmadıysa asansörü hedefler
    {
        SealData held = hands != null ? hands.HeldSeal() : null;
        CompassTargetKind wanted = held != null ? CompassTargetKind.Socket : CompassTargetKind.Seal;
        CompassTarget target = CompassTarget.FindNearest(transform.position, wanted, held);
        return target != null ? target : CompassTarget.FindNearest(transform.position, CompassTargetKind.Exit, held);
    }
}

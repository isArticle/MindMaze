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

    [Header("Kapaktaki mühür ışıkları")]
    [SerializeField] private Renderer[] sealLights;
    [SerializeField] private Material lightOn;
    [SerializeField] private Material lightOff;

    private Hands hands;
    private SanitySystem sanity;

    private void OnEnable() // takılan mühürleri dinler, ışıkları günceller
    {
        SealSocket.OnSealPlaced += HandleSealPlaced;
        UpdateLights();
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        SealSocket.OnSealPlaced -= HandleSealPlaced;
    }

    private void HandleSealPlaced(SealSocket socket) // mühür takılınca kapaktaki ışık yanar
    {
        UpdateLights();
    }

    private void UpdateLights() // takılan mühür sayısı kadar kapak ışığı yanar
    {
        int filled = SealSocket.CountFilled();

        for (int i = 0; i < sealLights.Length; i++)
        {
            sealLights[i].sharedMaterial = i < filled ? lightOn : lightOff;
        }
    }

    public void Bind(Hands owner, Hand heldIn) // pusulayı tutan oyuncuya bağlar; elde mühür var mı ve akıl sağlığı oradan okunur
    {
        hands = owner;
        sanity = owner.GetComponent<SanitySystem>();
    }

    private void Update() // iğneyi o anki hedefe döndürür; akıl sağlığı düşükse titretir, çok düşükse çıldırtır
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

    private CompassTarget CurrentTarget() // elde mühür varsa boş yuvayı, yoksa en yakın mührü hedefler
    {
        CompassTargetKind wanted = HoldsSeal() ? CompassTargetKind.Socket : CompassTargetKind.Seal;
        return CompassTarget.FindNearest(transform.position, wanted);
    }

    private bool HoldsSeal() // iki elden birinde mühür var mı
    {
        if (hands == null)
        {
            return false;
        }

        return hands.Get(Hand.Left) is SealData || hands.Get(Hand.Right) is SealData;
    }
}

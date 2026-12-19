using UnityEngine;

public class HandWallAvoid : MonoBehaviour
{
    [SerializeField] private Transform[] anchors;
    [Tooltip("Eşyanın ucu duvara bu kadar (m) yaklaşınca el geri çekilir.")]
    [SerializeField] private float margin = 0.05f;
    [Tooltip("Her elin önüne atılan ışının kalınlığı (m).")]
    [SerializeField] private float probeRadius = 0.05f;
    [SerializeField] private float maxPullBack = 1.2f;
    [Tooltip("Yandaki duvar için el en fazla bu kadar (m) ortaya doğru kayar.")]
    [SerializeField] private float maxSidePush = 0.3f;
    [SerializeField] private float followSpeed = 14f;
    [Tooltip("Duvardan uzaklaşırken geri çekilme, yaklaşırkenki hızın bu oranında gevşer.")]
    [SerializeField] private float releaseShare = 0.35f;
    [Tooltip("Duvara bu kadar yatık (0 = paralel, 1 = dik) bakılırsa etki sıfır; grazeFull üstünde tam etki, arası yumuşak geçiş.")]
    [SerializeField] private float grazeMin = 0.15f;
    [SerializeField] private float grazeFull = 0.5f;
    [SerializeField] private LayerMask obstacles = ~0;

    private Vector3[] written;
    private float[] pullBack;
    private float[] sidePush;
    private float[] sideSign;
    private MeshFilter[][] models;
    private int[] signatures;

    private void Awake() // her el için son yazılan konum, geri çekilme miktarı ve eldeki modelin mesh listesini tutacak dizileri hazırlar
    {
        written = new Vector3[anchors.Length];
        pullBack = new float[anchors.Length];
        sidePush = new float[anchors.Length];
        sideSign = new float[anchors.Length];

        for (int i = 0; i < anchors.Length; i++)
        {
            sideSign[i] = Mathf.Sign(anchors[i].localPosition.x);
        }
        models = new MeshFilter[anchors.Length][];
        signatures = new int[anchors.Length];
    }

    private void OnEnable() // açılınca geri çekilmeleri sıfırlar
    {
        if (pullBack != null)
        {
            System.Array.Clear(pullBack, 0, pullBack.Length);
            System.Array.Clear(sidePush, 0, sidePush.Length);
        }
    }

    private void LateUpdate() // her el için kendi önüne bakar: eldeki eşyanın ucu duvara girecekse sadece o eli, sadece gerektiği kadar geri çeker
    {
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

        for (int i = 0; i < anchors.Length; i++)
        {
            RefreshModels(i);
            float target = NeededPullBack(i, forward);
            float speed = target > pullBack[i] ? followSpeed : followSpeed * releaseShare;
            float next = Mathf.Lerp(pullBack[i], target, speed * Time.deltaTime);
            float sideTarget = NeededSidePush(i);
            float sideSpeed = sideTarget > sidePush[i] ? followSpeed : followSpeed * releaseShare;
            float sideNext = Mathf.Lerp(sidePush[i], sideTarget, sideSpeed * Time.deltaTime);
            ApplyOffset(i, next, sideNext);
            pullBack[i] = next;
            sidePush[i] = sideNext;
        }
    }

    private void RefreshModels(int index) // elin altındaki model değiştiyse (alma/bırakma) mesh listesini yeniler
    {
        Transform anchor = anchors[index];
        int signature = anchor.childCount;

        for (int i = 0; i < anchor.childCount; i++)
        {
            Transform child = anchor.GetChild(i);
            signature = signature * 31 + child.GetEntityId().GetHashCode() + (child.gameObject.activeSelf ? 1 : 0);
        }

        if (models[index] == null || signatures[index] != signature)
        {
            signatures[index] = signature;
            models[index] = anchor.GetComponentsInChildren<MeshFilter>(false);
        }
    }

    private float NeededPullBack(int index, Vector3 forward) // eşyanın ucu, elin önündeki duvardan taşıyorsa taşan kadarını verir (boş elde ve duvara yatık bakışta sıfıra yakın)
    {
        float tip = RestTipDistance(index, forward);

        if (float.IsNegativeInfinity(tip) || tip <= 0f)
        {
            return 0f;
        }

        Vector3 local = anchors[index].localPosition;
        Vector3 origin = transform.position + transform.right * local.x + Vector3.up * local.y;

        if (!Physics.SphereCast(origin, probeRadius, forward, out RaycastHit hit, tip, obstacles, QueryTriggerInteraction.Ignore))
        {
            return 0f;
        }

        float incidence = -Vector3.Dot(hit.normal, forward);
        float weight = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(grazeMin, grazeFull, incidence));
        return Mathf.Min((tip + margin - hit.distance) * weight, maxPullBack);
    }

    private float NeededSidePush(int index) // eşyanın yan ucu, elin yanındaki duvardan taşıyorsa taşan kadarını verir (el ortaya doğru kayar)
    {
        Vector3 outward = transform.right * sideSign[index];
        float extent = RestSideExtent(index, outward);

        if (float.IsNegativeInfinity(extent) || extent <= 0f)
        {
            return 0f;
        }

        Vector3 origin = transform.position + Vector3.up * anchors[index].localPosition.y;

        if (!Physics.SphereCast(origin, probeRadius, outward, out RaycastHit hit, extent + margin, obstacles, QueryTriggerInteraction.Ignore))
        {
            return 0f;
        }

        return Mathf.Clamp(extent + margin - hit.distance, 0f, maxSidePush);
    }

    private float RestSideExtent(int index, Vector3 outward) // eşyanın yan yöndeki en uzak ucunun, kayma olmasaydı kamera ekseninden uzaklığı (eşya yoksa eksi sonsuz)
    {
        float extent = float.NegativeInfinity;

        foreach (MeshFilter each in models[index])
        {
            if (each.sharedMesh == null)
            {
                continue;
            }

            Bounds bounds = each.sharedMesh.bounds;
            Matrix4x4 toWorld = each.transform.localToWorldMatrix;

            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 sign = new Vector3((corner & 1) * 2 - 1, ((corner >> 1) & 1) * 2 - 1, ((corner >> 2) & 1) * 2 - 1);
                Vector3 point = toWorld.MultiplyPoint3x4(bounds.center + Vector3.Scale(bounds.extents, sign));
                extent = Mathf.Max(extent, Vector3.Dot(point - transform.position, outward));
            }
        }

        return extent + sidePush[index];
    }

    private float RestTipDistance(int index, Vector3 forward) // eşyanın en uzak ucunun, geri çekilme olmasaydı kameradan yatay uzaklığı (eşya yoksa eksi sonsuz)
    {
        float tip = float.NegativeInfinity;

        foreach (MeshFilter each in models[index])
        {
            if (each.sharedMesh == null)
            {
                continue;
            }

            Bounds bounds = each.sharedMesh.bounds;
            Matrix4x4 toWorld = each.transform.localToWorldMatrix;

            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 sign = new Vector3((corner & 1) * 2 - 1, ((corner >> 1) & 1) * 2 - 1, ((corner >> 2) & 1) * 2 - 1);
                Vector3 point = toWorld.MultiplyPoint3x4(bounds.center + Vector3.Scale(bounds.extents, sign));
                tip = Mathf.Max(tip, Vector3.Dot(point - transform.position, forward));
            }
        }

        return tip + pullBack[index] * Vector3.Dot(transform.forward, forward);
    }

    private void ApplyOffset(int index, float back, float side) // çapanın başka script'ler tarafından verilen konumunu bozmadan üstüne geri çekmeyi ve ortaya kaymayı ekler
    {
        Transform anchor = anchors[index];
        Vector3 inward = Vector3.left * sideSign[index];
        Vector3 current = anchor.localPosition;
        bool untouched = current == written[index];
        Vector3 baseline = untouched ? current + Vector3.forward * pullBack[index] - inward * sidePush[index] : current;
        written[index] = baseline + Vector3.back * back + inward * side;
        anchor.localPosition = written[index];
    }
}

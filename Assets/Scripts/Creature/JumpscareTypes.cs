using System;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public abstract class JumpscareType
{
    [SerializeField] private bool enabled = true;
    [Tooltip("Hayalet bu kadar saniye bekler; oyuncu bakmazsa sessizce kaybolur.")]
    [SerializeField] private float lifetime = 6f;
    [Tooltip("Görününce atılmadan önce en az bu kadar saniye durur.")]
    [SerializeField] private float reactDelay;

    public bool Enabled => enabled;
    public float Lifetime => lifetime;
    public float ReactDelay => reactDelay;

    protected JumpscareType(float defaultLifetime, float defaultReactDelay) // türe özel varsayılan bekleme ve tepki süresi
    {
        lifetime = defaultLifetime;
        reactDelay = defaultReactDelay;
    }

    public abstract bool TryFindSpot(Transform view, LayerMask blockers, out Vector3 spot); // her tür hayaleti nereye koyacağına kendisi karar verir

    protected static Vector3 FlatForward(Transform view) // kameranın baktığı yönün yere paralel hali
    {
        return Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;
    }

    protected static float FreeDistance(Vector3 origin, Vector3 direction, float range, LayerMask blockers) // o yönde duvara kadar ne kadar boş yer olduğunu verir
    {
        if (Physics.Raycast(origin, direction, out RaycastHit hit, range, blockers, QueryTriggerInteraction.Ignore))
        {
            return hit.distance;
        }

        return range;
    }

    protected static bool TrySample(Vector3 desired, out Vector3 spot) // istenen noktaya en yakın yürünebilir zemini bulur (nokta kamera yüksekliğindedir, o yüzden arama yarıçapı kamera boyundan büyük olmalı)
    {
        bool found = NavMesh.SamplePosition(desired, out NavMeshHit hit, 2.5f, NavMesh.AllAreas);
        spot = hit.position;
        return found;
    }

    protected static bool TryPlaceInFront(Transform view, Vector3 direction, float distance, float margin, LayerMask blockers, out Vector3 spot) // verilen yönde duvar yoksa o mesafede bir nokta seçer
    {
        if (FreeDistance(view.position, direction, distance + margin, blockers) < distance + margin)
        {
            spot = Vector3.zero;
            return false;
        }

        return TrySample(view.position + direction * distance, out spot);
    }
}

[Serializable]
public class FrontJumpscare : JumpscareType
{
    [SerializeField] private float distance = 6f;
    [SerializeField] private float minDistance = 3.5f;
    [SerializeField] private float wallMargin = 0.8f;

    public FrontJumpscare() : base(4f, 0.8f) // önünde belirir, 0.8 sn gözünün önünde durup üstüne atılır
    {
    }

    public override bool TryFindSpot(Transform view, LayerMask blockers, out Vector3 spot) // oyuncunun baktığı yönde, duvara çarpmayan en uzak uygun noktaya
    {
        for (float tryDistance = distance; tryDistance >= minDistance; tryDistance -= 1f)
        {
            if (TryPlaceInFront(view, FlatForward(view), tryDistance, wallMargin, blockers, out spot))
            {
                return true;
            }
        }

        spot = Vector3.zero;
        return false;
    }
}

[Serializable]
public class BehindJumpscare : JumpscareType
{
    [SerializeField] private float distance = 2f;
    [SerializeField] private float minDistance = 1.2f;
    [SerializeField] private float wallMargin = 0.2f;

    public BehindJumpscare() : base(6f, 0f) // arkada 6 sn bekler, dönünce anında atılır
    {
    }

    public override bool TryFindSpot(Transform view, LayerMask blockers, out Vector3 spot) // oyuncunun arkasına, duvar varsa daha yakına
    {
        for (float tryDistance = distance; tryDistance >= minDistance; tryDistance -= 0.4f)
        {
            if (TryPlaceInFront(view, -FlatForward(view), tryDistance, wallMargin, blockers, out spot))
            {
                return true;
            }
        }

        spot = Vector3.zero;
        return false;
    }
}

[Serializable]
public class CornerJumpscare : JumpscareType
{
    [Tooltip("Önündeki duvar (dönemeç) en az/en çok bu kadar uzakta olmalı.")]
    [SerializeField] private float minWallDistance = 4f;
    [SerializeField] private float maxWallDistance = 12f;
    [Tooltip("Dönemecin yanında en az bu kadar açık yol olmalı.")]
    [SerializeField] private float minOpening = 3f;
    [SerializeField] private float aroundDistance = 2.5f;

    public CornerJumpscare() : base(12f, 0f) // köşede 12 sn bekler (oyuncu yürüyüp gelsin), görünce anında atılır
    {
    }

    public override bool TryFindSpot(Transform view, LayerMask blockers, out Vector3 spot) // önündeki dönemecin hemen arkasına, şu an görünmeyen bir yere
    {
        Vector3 forward = FlatForward(view);
        float wallDistance = FreeDistance(view.position, forward, maxWallDistance, blockers);
        spot = Vector3.zero;

        if (wallDistance < minWallDistance || wallDistance >= maxWallDistance)
        {
            return false;
        }

        Vector3 corner = view.position + forward * (wallDistance - 1.5f);
        Vector3 side = UnityEngine.Random.value < 0.5f ? Vector3.Cross(Vector3.up, forward) : Vector3.Cross(forward, Vector3.up);

        if (FreeDistance(corner, side, minOpening, blockers) < minOpening)
        {
            side = -side;
        }

        if (FreeDistance(corner, side, minOpening, blockers) < minOpening)
        {
            return false;
        }

        return TrySample(corner + side * aroundDistance, out spot) && IsHidden(view.position, spot, blockers);
    }

    private static bool IsHidden(Vector3 eye, Vector3 spot, LayerMask blockers) // nokta şu an duvarın arkasında mı (oyuncu henüz göremiyor mu)
    {
        return Physics.Linecast(eye, spot + Vector3.up, blockers, QueryTriggerInteraction.Ignore);
    }
}

[Serializable]
public class TorchOutJumpscare : JumpscareType
{
    [SerializeField] private float distance = 1.6f;
    [SerializeField] private float wallMargin = 0.3f;

    public TorchOutJumpscare() : base(3f, 0.4f) // meşale sönünce önünde belirir, yarım saniye durup atılır
    {
    }

    public override bool TryFindSpot(Transform view, LayerMask blockers, out Vector3 spot) // oyuncunun tam önüne, duvar yoksa
    {
        return TryPlaceInFront(view, FlatForward(view), distance, wallMargin, blockers, out spot);
    }
}

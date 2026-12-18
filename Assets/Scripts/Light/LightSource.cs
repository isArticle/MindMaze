using System.Collections.Generic;
using UnityEngine;

public abstract class LightSource : MonoBehaviour, ILightSource
{
    private static readonly List<ILightSource> litSources = new List<ILightSource>();

    [SerializeField] private float radius = 10f;
    [SerializeField] private Light lightComponent;
    [SerializeField] private ParticleSystem flameEffect;
    [Tooltip("Işıkla nokta arasında duvar olup olmadığı bu yükseklikte bakılır.")]
    [SerializeField] private float wallCheckHeight = 1.2f;

    private static readonly RaycastHit[] wallHits = new RaycastHit[16];

    private bool isLit;

    public bool IsLit => isLit;
    public float Radius => radius;
    public Vector3 Position => transform.position;
    public virtual bool RestoresSanity => true;
    protected Light LightComponent => lightComponent;
    protected ParticleSystem FlameEffect => flameEffect;
    protected virtual Vector3 WallCheckOrigin => Position;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken yanan ışık listesini temizler
    {
        litSources.Clear();
    }

    public static bool IsPointLit(Vector3 point) // nokta herhangi bir yanan ışığın içinde mi
    {
        return AnyLightContains(point, false);
    }

    public static bool IsPointInRestoringLight(Vector3 point) // nokta akıl sağlığı dolduran bir ışığın içinde mi
    {
        return AnyLightContains(point, true);
    }

    private static bool AnyLightContains(Vector3 point, bool restoringOnly) // yanan ışıkları tek tek kontrol eder
    {
        foreach (ILightSource source in litSources)
        {
            bool counts = !restoringOnly || source.RestoresSanity;

            if (counts && source.Contains(point))
            {
                return true;
            }
        }

        return false;
    }

    public bool Contains(Vector3 point) // nokta bu ışığın yarıçapında ve arada duvar yok mu
    {
        float sqrDistance = (point - Position).sqrMagnitude;
        return sqrDistance <= radius * radius && !IsWallBetween(point);
    }

    private bool IsWallBetween(Vector3 point) // ışıkla nokta arasında duvar ya da kapalı kayan duvar var mı
    {
        Vector3 origin = WallCheckOrigin;
        origin.y = wallCheckHeight;
        point.y = wallCheckHeight;
        Vector3 toPoint = point - origin;

        if (toPoint == Vector3.zero)
        {
            return false;
        }

        int count = Physics.RaycastNonAlloc(origin, toPoint.normalized, wallHits, toPoint.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            if (IsWall(wallHits[i].collider))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsWall(Collider surface) // oyuncu, yaratık ve etkileşilebilen objeler ışığı kesmez
    {
        bool isActor = surface.GetComponentInParent<CharacterController>() != null || surface.GetComponentInParent<Creature>() != null;
        return !isActor && surface.GetComponentInParent<IInteractable>() == null;
    }

    protected abstract bool ShouldBeLit(); // ışığın ne zaman yanacağına alt sınıf karar verir

    protected virtual void Awake() // başta ışığı ve alevi kapatır
    {
        ApplyVisuals(false);
    }

    protected virtual void Update() // ışığı alt sınıfın kararına göre yakar/söndürür
    {
        SetLit(ShouldBeLit());
    }

    protected virtual void OnDisable() // obje kapanınca ışığı söndürür
    {
        SetLit(false);
    }

    private void SetLit(bool lit) // ışığı yanan ışıklar listesine ekler/çıkarır
    {
        if (isLit == lit)
        {
            return;
        }

        isLit = lit;

        if (lit)
        {
            litSources.Add(this);
        }
        else
        {
            litSources.Remove(this);
        }

        ApplyVisuals(lit);
    }

    private void ApplyVisuals(bool lit) // ışık bileşeni ve alev efekti buradan açılıp kapanıyor
    {
        lightComponent.enabled = lit;

        if (flameEffect == null)
        {
            return;
        }

        if (lit)
        {
            flameEffect.Play();
        }
        else
        {
            flameEffect.Stop();
        }
    }
}

using System;
using UnityEngine;

public class CreatureSenses : MonoBehaviour
{
    public event Action<Vector3> OnHeard;

    [Header("Görme")]
    [SerializeField] private float viewDistance = 16f;
    [SerializeField] private float viewAngle = 120f;
    [Tooltip("Bu kadar yakındaki oyuncuyu arkasında olsa da fark eder.")]
    [SerializeField] private float closeSenseDistance = 2.5f;
    [SerializeField] private float eyeHeight = 0.6f;
    [Tooltip("Oyuncunun kökünden ne kadar yukarıya bakılacağı (göğüs/kafa).")]
    [SerializeField] private float targetHeight = 0.8f;
    [SerializeField] private LayerMask visionBlockers = ~0;

    [Header("Vuruş")]
    [Tooltip("Vuruş yolu bu kalınlıkta kontrol edilir; parmaklık aralığından vurulamaz.")]
    [SerializeField] private float strikeRadius = 0.2f;

    [Header("Duyma")]
    [Tooltip("Gürültü yarıçapı bu çarpanla büyür/küçülür.")]
    [SerializeField] private float hearingMultiplier = 1f;

    private void OnEnable() // dünyadaki gürültüleri dinlemeye başlar
    {
        NoiseEmitter.OnNoise += HandleNoise;
    }

    private void OnDisable() // gürültü aboneliğini bırakır
    {
        NoiseEmitter.OnNoise -= HandleNoise;
    }

    public bool CanSee(Transform target) // hedef görüş mesafesinde, görüş açısında ve arada duvar yoksa görür; çok yakınsa her yönden fark eder
    {
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPoint = target.position + Vector3.up * targetHeight;
        Vector3 toTarget = targetPoint - eye;
        float distance = toTarget.magnitude;

        if (distance > viewDistance)
        {
            return false;
        }

        bool inCone = Vector3.Angle(transform.forward, toTarget) <= viewAngle * 0.5f;

        if (!inCone && distance > closeSenseDistance)
        {
            return false;
        }

        return HasClearLine(eye, toTarget, distance, target);
    }

    public bool CanSeePoint(Vector3 point) // noktaya mesafesi, görüş açısı ve arada duvar olup olmadığına bakar (yaratığın bir yeri şu an görüp görmediği)
    {
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 toPoint = point - eye;
        float distance = toPoint.magnitude;
        bool inCone = Vector3.Angle(transform.forward, toPoint) <= viewAngle * 0.5f;

        if (distance > viewDistance || (!inCone && distance > closeSenseDistance))
        {
            return false;
        }

        return !Physics.Raycast(eye, toPoint, distance, visionBlockers, QueryTriggerInteraction.Ignore);
    }

    public bool CanStrike(Transform target) // yaratıkla hedef arasında duvar ya da parmaklık yoksa vurabilir
    {
        Vector3 toTarget = target.position - transform.position;

        if (!Physics.SphereCast(transform.position, strikeRadius, toTarget.normalized, out RaycastHit hit, toTarget.magnitude, visionBlockers, QueryTriggerInteraction.Ignore))
        {
            return true;
        }

        return hit.transform.IsChildOf(target) || hit.collider.GetComponentInParent<Creature>() != null;
    }

    private bool HasClearLine(Vector3 eye, Vector3 direction, float distance, Transform target) // ışın ilk olarak hedefe çarpıyorsa (ya da hiçbir şeye çarpmıyorsa) arada duvar yoktur
    {
        if (!Physics.Raycast(eye, direction, out RaycastHit hit, distance, visionBlockers, QueryTriggerInteraction.Ignore))
        {
            return true;
        }

        return hit.transform.IsChildOf(target);
    }

    private void HandleNoise(Vector3 position, float radius) // gürültü duyma yarıçapı içindeyse duyduğunu bildirir
    {
        float reach = radius * hearingMultiplier;

        if ((position - transform.position).sqrMagnitude <= reach * reach)
        {
            OnHeard?.Invoke(position);
        }
    }

    private void OnDrawGizmosSelected() // sahnede görüş mesafesini ve görüş açısını çizer (ayar yaparken görmek için)
    {
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 left = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(eye, eye + left * viewDistance);
        Gizmos.DrawLine(eye, eye + right * viewDistance);
        Gizmos.DrawWireSphere(transform.position, closeSenseDistance);
    }
}

using UnityEngine;

public class VanishDrift : MonoBehaviour
{
    [SerializeField] private ParticleSystem system;
    [Tooltip("Süzülme yönü bu katmanlara çarpmadan seçilir (duvarlar).")]
    [SerializeField] private LayerMask obstacles = ~0;
    [Tooltip("En fazla bu kadar uzağa süzülür (m).")]
    [SerializeField] private float maxDistance = 5f;
    [Tooltip("Hayaletin duvara en fazla bu kadar yaklaşmasına izin verilir (hayalet yarıçapı + pay).")]
    [SerializeField] private float clearance = 0.8f;
    [SerializeField] private float minUpAngle = 5f;
    [SerializeField] private float maxUpAngle = 45f;
    [SerializeField] private int attempts = 10;

    private void OnEnable() // efekt çıkınca rastgele yönlerden duvara değmeden en uzağa gideni seçip hayaleti o yöne süzdürür
    {
        Vector3 bestDirection = Vector3.up;
        float bestDistance = 0f;

        for (int i = 0; i < attempts && bestDistance < maxDistance; i++)
        {
            Vector3 direction = RandomDirection();
            float free = FreeDistance(direction);

            if (free > bestDistance)
            {
                bestDistance = free;
                bestDirection = direction;
            }
        }

        float lifetime = system.main.startLifetime.constant;
        Drift(bestDirection * (bestDistance / lifetime));
    }

    private Vector3 RandomDirection() // rastgele yatay yön ve hafif yukarı eğim verir
    {
        float yaw = Random.Range(0f, 360f);
        float pitch = Random.Range(minUpAngle, maxUpAngle);
        return Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward;
    }

    private float FreeDistance(Vector3 direction) // bu yönde duvara çarpmadan gidilebilecek mesafeyi verir (pay çıkarılmış)
    {
        bool blocked = Physics.SphereCast(transform.position, clearance, direction, out RaycastHit hit, maxDistance + clearance, obstacles, QueryTriggerInteraction.Ignore);
        float free = blocked ? hit.distance : maxDistance;
        return Mathf.Clamp(free, 0f, maxDistance);
    }

    private void Drift(Vector3 velocity) // parçacığa sabit hız verir (dünya uzayında)
    {
        ParticleSystem.VelocityOverLifetimeModule drift = system.velocityOverLifetime;
        drift.enabled = true;
        drift.space = ParticleSystemSimulationSpace.World;
        drift.x = new ParticleSystem.MinMaxCurve(velocity.x);
        drift.y = new ParticleSystem.MinMaxCurve(velocity.y);
        drift.z = new ParticleSystem.MinMaxCurve(velocity.z);
    }
}

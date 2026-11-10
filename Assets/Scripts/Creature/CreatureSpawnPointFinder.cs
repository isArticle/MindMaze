using UnityEngine;
using UnityEngine.AI;

public class CreatureSpawnPointFinder : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float minDistance = 15f;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private int maxAttempts = 10;
    [SerializeField] private float navMeshSampleRange = 3f;
    [Tooltip("Duvar üstü gibi oyuncudan çok yüksek/alçak noktaları reddeder.")]
    [SerializeField] private float maxHeightDifference = 2f;
    [Tooltip("Görünürlük kontrolünde yaratığın hangi yüksekliğine bakılacağı.")]
    [SerializeField] private float visibilityCheckHeight = 1f;
    [SerializeField] private LayerMask visionBlockers = ~0;

    public bool TryFind(Vector3 center, out Vector3 point) // uygun doğuş noktası bulana kadar birkaç kez dener
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            if (TrySample(center, out point) && IsValid(center, point))
            {
                return true;
            }
        }

        point = Vector3.zero;
        return false;
    }

    private bool TrySample(Vector3 center, out Vector3 point) // oyuncunun etrafındaki çemberden rastgele bir NavMesh noktası seçer
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float distance = Random.Range(minDistance, maxDistance);
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;

        bool found = NavMesh.SamplePosition(center + offset, out NavMeshHit hit, navMeshSampleRange, NavMesh.AllAreas);
        point = hit.position;
        return found;
    }

    private bool IsValid(Vector3 center, Vector3 point) // noktayı ışıkta, duvar üstünde veya görünürse reddeder
    {
        bool tooHighOrLow = Mathf.Abs(point.y - center.y) > maxHeightDifference;

        if (tooHighOrLow)
        {
            return false;
        }

        if (LightSource.IsPointLit(point))
        {
            return false;
        }

        return !IsVisibleToCamera(point);
    }

    private bool IsVisibleToCamera(Vector3 point) // kamera noktayı görüyor mu, raycast ile kontrol eder
    {
        Vector3 target = point + Vector3.up * visibilityCheckHeight;
        Vector3 viewport = playerCamera.WorldToViewportPoint(target);

        bool inFront = viewport.z > 0f;
        bool insideScreen = viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f;

        if (!inFront || !insideScreen)
        {
            return false;
        }

        Vector3 origin = playerCamera.transform.position;
        Vector3 toTarget = target - origin;
        bool blocked = Physics.Raycast(origin, toTarget.normalized, toTarget.magnitude, visionBlockers, QueryTriggerInteraction.Ignore);

        return !blocked;
    }
}

using System;
using System.Collections;
using UnityEngine;

public class PhantomCreature : MonoBehaviour
{
    public static event Action OnJumpscare;
    public static event Action<Vector3> OnAmbushStarted;
    public event Action<PhantomCreature> OnVanished;

    [Tooltip("Zeminden yükseklik; gerçek yaratığın NavMeshAgent Base Offset'i ile aynı olmalı.")]
    [SerializeField] private float heightOffset = 1f;

    [Header("Jumpscare (arkada pusu)")]
    [SerializeField] private float ambushLookAngle = 35f;
    [SerializeField] private LayerMask visionBlockers = ~0;
    [SerializeField] private float lungeDuration = 0.2f;
    [Tooltip("Uzaktan atılırken hız; süre en az mesafe/hız kadar olur.")]
    [SerializeField] private float lungeSpeed = 14f;
    [Tooltip("Kameranın önüne varınca yüzünde bu kadar saniye kalır, sonra kaybolur.")]
    [SerializeField] private float holdAfterLunge = 0.4f;
    [SerializeField] private float lungeStopDistance = 0.5f;

    private Transform viewer;
    private float timer;
    private float activeLifetime;
    private float reactDelay;
    private bool isLunging;

    public void ShowAmbush(Transform cameraTransform, JumpscareType type) // pusuda bekleyen, görülünce üstüne atılan hayalet; süreleri türünden alır
    {
        Show(cameraTransform, type.Lifetime, type.ReactDelay);
        OnAmbushStarted?.Invoke(transform.position);
    }

    private void Show(Transform cameraTransform, float duration, float delay) // hayaleti zeminden kaldırır, oyuncuya döndürüp görünür yapar
    {
        viewer = cameraTransform;
        timer = 0f;
        activeLifetime = duration;
        reactDelay = delay;
        isLunging = false;
        transform.position += Vector3.up * heightOffset;

        Vector3 toViewer = viewer.position - transform.position;
        toViewer.y = 0f;
        transform.rotation = Quaternion.LookRotation(toViewer);
    }

    private void Update() // bakılınca kaybolur ya da atılır; süresi dolarsa sessizce gider
    {
        if (isLunging)
        {
            return;
        }

        timer += Time.deltaTime;

        bool seen = IsLookedAt(ambushLookAngle) && HasLineOfSight();

        if (seen && timer >= reactDelay)
        {
            StartCoroutine(LungeRoutine());
        }
        else if (timer >= activeLifetime)
        {
            OnVanished?.Invoke(this);
        }
    }

    private IEnumerator LungeRoutine() // hayalet bir anda kameranın önüne atılır, korkutup yok olur
    {
        isLunging = true;
        OnJumpscare?.Invoke();

        Vector3 start = transform.position;
        Vector3 end = viewer.position + viewer.forward * lungeStopDistance - Vector3.up * 0.3f;
        float duration = Mathf.Max(lungeDuration, Vector3.Distance(start, end) / lungeSpeed);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, elapsed / duration);
            yield return null;
        }

        transform.position = end;
        yield return new WaitForSeconds(holdAfterLunge);
        OnVanished?.Invoke(this);
    }

    private bool HasLineOfSight() // kamerayla hayalet arasında duvar yok mu (köşe arkasındayken atılmasın)
    {
        return !Physics.Linecast(viewer.position, transform.position, visionBlockers, QueryTriggerInteraction.Ignore);
    }

    private bool IsLookedAt(float angle) // kameranın baktığı yön hayalete verilen açıdan yakın mı
    {
        Vector3 toPhantom = transform.position - viewer.position;
        return Vector3.Angle(viewer.forward, toPhantom) <= angle;
    }
}

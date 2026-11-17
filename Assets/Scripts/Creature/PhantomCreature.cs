using System;
using System.Collections;
using UnityEngine;

public class PhantomCreature : MonoBehaviour
{
    public static event Action<Vector3> OnPhantomVanished;
    public static event Action OnJumpscare;
    public event Action<PhantomCreature> OnVanished;

    [SerializeField] private float lookAngle = 7f;
    [SerializeField] private float lifetime = 2.5f;
    [Tooltip("Zeminden yükseklik; gerçek yaratığın NavMeshAgent Base Offset'i ile aynı olmalı.")]
    [SerializeField] private float heightOffset = 1f;

    [Header("Jumpscare (arkada pusu)")]
    [SerializeField] private float ambushLookAngle = 35f;
    [SerializeField] private LayerMask visionBlockers = ~0;
    [SerializeField] private float lungeDuration = 0.2f;
    [SerializeField] private float lungeStopDistance = 0.5f;

    private Transform viewer;
    private float timer;
    private float activeLifetime;
    private float reactDelay;
    private bool isAmbush;
    private bool isLunging;

    public void ShowGlimpse(Transform cameraTransform) // göz ucunda kısa süre görünen, bakınca kaybolan hayalet
    {
        Show(cameraTransform, false, lifetime, 0f);
    }

    public void ShowAmbush(Transform cameraTransform, JumpscareType type) // pusuda bekleyen, görülünce üstüne atılan hayalet; süreleri türünden alır
    {
        Show(cameraTransform, true, type.Lifetime, type.ReactDelay);
    }

    private void Show(Transform cameraTransform, bool ambush, float duration, float delay) // hayaleti zeminden kaldırır, oyuncuya döndürüp görünür yapar
    {
        viewer = cameraTransform;
        timer = 0f;
        isAmbush = ambush;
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

        bool seen = isAmbush ? IsLookedAt(ambushLookAngle) && HasLineOfSight() : IsLookedAt(lookAngle);

        if (seen && timer >= reactDelay)
        {
            React();
        }
        else if (timer >= activeLifetime)
        {
            OnVanished?.Invoke(this);
        }
    }

    private void React() // göz ucundaysa kaybolma sesiyle yok olur, pusudaysa oyuncunun üstüne atılır
    {
        if (isAmbush)
        {
            StartCoroutine(LungeRoutine());
            return;
        }

        OnPhantomVanished?.Invoke(transform.position);
        OnVanished?.Invoke(this);
    }

    private IEnumerator LungeRoutine() // hayalet bir anda kameranın önüne atılır, korkutup yok olur
    {
        isLunging = true;
        OnJumpscare?.Invoke();

        Vector3 start = transform.position;
        Vector3 end = viewer.position + viewer.forward * lungeStopDistance - Vector3.up * 0.3f;
        float elapsed = 0f;

        while (elapsed < lungeDuration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, elapsed / lungeDuration);
            yield return null;
        }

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

using System;
using UnityEngine;

public class NightmareRoom : MonoBehaviour
{
    public static event Action<Vector3> OnStarted;

    [SerializeField] private SanitySystem sanity;
    [SerializeField] private SealData memory;
    [Tooltip("Odanın merkezi (mührün durduğu kaide).")]
    [SerializeField] private Transform center;
    [Tooltip("Altara bu kadar mühür konunca son mühür ortaya çıkar.")]
    [SerializeField] private int sealsToReveal = 2;
    [Tooltip("Altara yeterli mühür konana kadar gizli kalan mühür.")]
    [SerializeField] private GameObject sealObject;
    [Tooltip("Mühür açığa çıkınca açılan pusula işaretçisi.")]
    [SerializeField] private CompassTarget compassMarker;
    [SerializeField] private float triggerRadius = 10f;

    private bool isTriggered;

    private void Awake() // mühür ve pusula işaretçisi altara yeterli mühür konana kadar gizli başlar
    {
        sealObject.SetActive(false);
        compassMarker.enabled = false;
    }

    private void OnEnable() // altara mühür konmasını ve mührün alınmasını dinler
    {
        SealSocket.OnSealPlaced += HandleSealPlaced;
        WorldItem.OnPickedUp += HandlePickedUp;
        GameManager.OnRespawned += HandleRespawned;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        SealSocket.OnSealPlaced -= HandleSealPlaced;
        WorldItem.OnPickedUp -= HandlePickedUp;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void HandleSealPlaced(SealSocket socket) // altara yeterli mühür konunca son mühür ortaya çıkar; son mühür de konunca kilit açılır, akıl sağlığı yavaş yavaş dolar
    {
        if (isTriggered && SealSocket.CountFilled() > sealsToReveal)
        {
            sanity.Unlock();
            return;
        }

        if (SealSocket.CountFilled() < sealsToReveal || sealObject == null || compassMarker == null)
        {
            return;
        }

        sealObject.SetActive(true);
        compassMarker.enabled = true;
    }

    private void HandleRespawned() // oyuncu ölünce çöküş sıfırlanır; mühür yerde kalmışsa yeniden alınca tekrar başlar
    {
        isTriggered = false;
    }

    private void HandlePickedUp(ItemData item, Vector3 at) // son mühür odadan alınınca akıl sağlığı çöker
    {
        bool isMemory = item == memory && (at - center.position).sqrMagnitude < triggerRadius * triggerRadius;

        if (isMemory)
        {
            Begin();
        }
    }

    private void Begin() // akıl sağlığını sıfıra düşürüp kilitler (mühür alınınca ya da test modundan); bir kez çalışır
    {
        if (!isTriggered)
        {
            isTriggered = true;
            sanity.Collapse();
            OnStarted?.Invoke(center.position);
        }
    }
}

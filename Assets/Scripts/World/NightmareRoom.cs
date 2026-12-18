using System;
using UnityEngine;

public class NightmareRoom : MonoBehaviour
{
    public static event Action<Vector3> OnStarted;

    [SerializeField] private SanitySystem sanity;
    [SerializeField] private SealData memory;
    [Tooltip("Odanın merkezi (mührün durduğu kaide).")]
    [SerializeField] private Transform center;
    [Tooltip("Asansör açılana kadar gizli kalan mühür.")]
    [SerializeField] private GameObject sealObject;
    [Tooltip("Mühür açığa çıkınca açılan pusula işaretçisi.")]
    [SerializeField] private CompassTarget compassMarker;
    [SerializeField] private float triggerRadius = 10f;

    private bool isTriggered;

    private void Awake() // mühür ve pusula işaretçisi asansör açılana kadar gizli başlar
    {
        sealObject.SetActive(false);
        compassMarker.enabled = false;
    }

    private void OnEnable() // asansörün açılmasını ve mührün alınmasını dinler
    {
        Elevator.OnOpened += HandleElevatorOpened;
        WorldItem.OnPickedUp += HandlePickedUp;
        GameManager.OnRespawned += HandleRespawned;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        Elevator.OnOpened -= HandleElevatorOpened;
        WorldItem.OnPickedUp -= HandlePickedUp;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void HandleElevatorOpened(Vector3 position) // asansör açılınca son mühür ortaya çıkar, pusula artık buraya götürür
    {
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

    public void Begin() // akıl sağlığını sıfıra düşürüp kilitler (mühür alınınca ya da test modundan); bir kez çalışır
    {
        if (!isTriggered)
        {
            isTriggered = true;
            sanity.Collapse();
            OnStarted?.Invoke(center.position);
        }
    }
}

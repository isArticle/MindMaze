using System;
using System.Collections;
using UnityEngine;

public class NightmareRoom : MonoBehaviour
{
    public static event Action<Vector3> OnStarted;

    [SerializeField] private NightmareGate gate;
    [Tooltip("Odanın merkezi (mührün durduğu kaide).")]
    [SerializeField] private Transform center;
    [SerializeField] private CreatureSpawner spawner;
    [SerializeField] private SealData memory;
    [Tooltip("Yaratıkların doğacağı noktalar.")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float triggerRadius = 10f;
    [SerializeField] private float spawnDelay = 1.5f;
    [Tooltip("Kapının kapalı kaldığı süre (saniye); sonra yaratıklar kaybolur, kapı açılır.")]
    [SerializeField] private float duration = 25f;

    private bool isTriggered;

    private void OnEnable() // mührün alınmasını dinler
    {
        WorldItem.OnPickedUp += HandlePickedUp;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        WorldItem.OnPickedUp -= HandlePickedUp;
    }

    private void HandlePickedUp(ItemData item, Vector3 at) // anı mührü odadan alınınca kâbus başlar
    {
        bool isMemory = item == memory && (at - center.position).sqrMagnitude < triggerRadius * triggerRadius;

        if (isMemory && !isTriggered)
        {
            isTriggered = true;
            StartCoroutine(NightmareRoutine());
        }
    }

    private IEnumerator NightmareRoutine() // kapı kapanır, yaratıklar doğar, süre dolunca yaratıklar kaybolup kapı açılır
    {
        gate.Seal();
        OnStarted?.Invoke(center.position);
        yield return new WaitForSeconds(spawnDelay);

        foreach (Transform point in spawnPoints)
        {
            spawner.SpawnSiege(point.position);
        }

        yield return new WaitForSeconds(duration);
        spawner.EndSiege();
        gate.Release();
    }
}

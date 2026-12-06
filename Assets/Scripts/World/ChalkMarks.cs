using System.Collections.Generic;
using UnityEngine;

public class ChalkMarks : MonoBehaviour
{
    [SerializeField] private ChalkMark markPrefab;
    [Tooltip("Aynı anda duvarda en fazla bu kadar iz kalır; fazlası en eskiyi geri alır.")]
    [SerializeField] private int maxMarks = 30;

    private ObjectPool<ChalkMark> pool;
    private readonly Queue<ChalkMark> active = new Queue<ChalkMark>();

    private void Awake() // iz havuzunu kurar
    {
        pool = new ObjectPool<ChalkMark>(markPrefab, maxMarks, transform);
    }

    private void OnEnable() // çizim isteklerini dinler
    {
        ChalkUse.OnMarkRequested += HandleMarkRequested;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        ChalkUse.OnMarkRequested -= HandleMarkRequested;
    }

    private void HandleMarkRequested(Vector3 point, Vector3 normal, Vector3 along) // havuzdan iz alır, doluysa en eski izi geri verir
    {
        if (active.Count >= maxMarks)
        {
            pool.Return(active.Dequeue());
        }

        ChalkMark mark = pool.Get(point, Quaternion.identity);
        mark.Show(point, normal, along);
        active.Enqueue(mark);
    }
}

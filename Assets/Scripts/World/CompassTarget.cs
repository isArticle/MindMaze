using System.Collections.Generic;
using UnityEngine;

public enum CompassTargetKind
{
    Seal,
    Socket,
    Exit
}

public class CompassTarget : MonoBehaviour
{
    private static readonly List<CompassTarget> active = new List<CompassTarget>();

    [SerializeField] private CompassTargetKind kind;

    private SealSocket socket;

    public bool IsAvailable => socket == null || !socket.IsFilled;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken hedef listesini temizler
    {
        active.Clear();
    }

    public static CompassTarget FindNearest(Vector3 from, CompassTargetKind wanted, SealData held) // bu türdeki en yakın uygun hedefi verir (yuvalar sadece eldeki mührü kabul ediyorsa), yoksa null
    {
        CompassTarget nearest = null;
        float nearestSqr = float.MaxValue;

        foreach (CompassTarget target in active)
        {
            if (target.kind != wanted || !target.IsAvailable)
            {
                continue;
            }

            if (wanted == CompassTargetKind.Socket && target.socket != null && !target.socket.Accepts(held))
            {
                continue;
            }

            float sqr = (target.transform.position - from).sqrMagnitude;

            if (sqr < nearestSqr)
            {
                nearestSqr = sqr;
                nearest = target;
            }
        }

        return nearest;
    }

    private void Awake() // yuvaysa dolu olup olmadığını okumak için yuvayı alır
    {
        socket = GetComponent<SealSocket>();
    }

    private void OnEnable() // hedef listesine katılır
    {
        active.Add(this);
    }

    private void OnDisable() // hedef listesinden çıkar (mühür yerden alınınca yok olur)
    {
        active.Remove(this);
    }
}

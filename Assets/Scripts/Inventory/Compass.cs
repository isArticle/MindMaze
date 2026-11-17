using UnityEngine;

public class Compass : MonoBehaviour, IHeldItem
{
    [SerializeField] private Transform needle;
    [SerializeField] private float turnSpeed = 6f;
    [SerializeField] private float idleSpinSpeed = 90f;

    private Hands hands;

    public void Bind(Hands owner, Hand heldIn) // pusulayı tutan oyuncuya bağlar, elde mühür var mı oradan okunur
    {
        hands = owner;
    }

    private void Update() // iğneyi o anki hedefe döndürür, hedef yoksa yavaşça döndürür
    {
        CompassTarget target = CurrentTarget();

        if (target == null)
        {
            needle.Rotate(Vector3.up, idleSpinSpeed * Time.deltaTime, Space.Self);
            return;
        }

        Vector3 direction = transform.InverseTransformDirection(target.transform.position - transform.position);
        float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        Quaternion goal = Quaternion.Euler(0f, angle, 0f);

        needle.localRotation = Quaternion.Slerp(needle.localRotation, goal, turnSpeed * Time.deltaTime);
    }

    private CompassTarget CurrentTarget() // elde mühür varsa boş yuvayı, yoksa en yakın mührü hedefler
    {
        CompassTargetKind wanted = HoldsSeal() ? CompassTargetKind.Socket : CompassTargetKind.Seal;
        return CompassTarget.FindNearest(transform.position, wanted);
    }

    private bool HoldsSeal() // iki elden birinde mühür var mı
    {
        if (hands == null)
        {
            return false;
        }

        return hands.Get(Hand.Left) is SealData || hands.Get(Hand.Right) is SealData;
    }
}

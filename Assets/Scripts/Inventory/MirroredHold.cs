using UnityEngine;

public class MirroredHold : MonoBehaviour, IHeldItem
{
    [SerializeField] private Transform body;

    public void Bind(Hands owner, Hand heldIn) // sağ elde modelin duruşunu sol eldekinin aynası yapar
    {
        if (heldIn != Hand.Right)
        {
            return;
        }

        Quaternion turn = body.localRotation;
        body.localRotation = new Quaternion(turn.x, -turn.y, -turn.z, turn.w);
        Vector3 position = body.localPosition;
        body.localPosition = new Vector3(-position.x, position.y, position.z);
    }
}

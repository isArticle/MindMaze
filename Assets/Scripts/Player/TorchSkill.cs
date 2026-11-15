using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TorchSkill : MonoBehaviour
{
    public static event Action<Hand> OnSkillUsed;

    [SerializeField] private Hands hands;
    [SerializeField] private ItemData torchItem;
    [SerializeField] private InputActionReference leftHandAction;
    [SerializeField] private InputActionReference rightHandAction;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float range = 4f;
    [SerializeField] private float durabilityCost = 20f;
    [Tooltip("Her elin bekleme süresi ayrı sayılır.")]
    [SerializeField] private float cooldown = 10f;
    [SerializeField] private LayerMask hitMask = ~0;

    private readonly float[] readyTimes = new float[2];

    private void OnEnable() // sol ve sağ tık tuşlarını açar
    {
        leftHandAction.action.Enable();
        rightHandAction.action.Enable();
    }

    private void OnDisable() // sol ve sağ tık tuşlarını kapatır
    {
        leftHandAction.action.Disable();
        rightHandAction.action.Disable();
    }

    private void Update() // sol tık sol eldeki, sağ tık sağ eldeki meşaleyi kullanır
    {
        if (leftHandAction.action.WasPressedThisFrame())
        {
            TryUse(Hand.Left);
        }

        if (rightHandAction.action.WasPressedThisFrame())
        {
            TryUse(Hand.Right);
        }
    }

    private void TryUse(Hand hand) // o elin beklemesi bittiyse ve elde yanan meşale varsa yeteneği kullanır
    {
        bool onCooldown = Time.time < readyTimes[(int)hand];
        bool holdsTorch = hands.Get(hand) == torchItem;

        if (onCooldown || !holdsTorch || hands.GetDurability(hand) <= 0f)
        {
            return;
        }

        hands.SetDurability(hand, hands.GetDurability(hand) - durabilityCost);
        readyTimes[(int)hand] = Time.time + cooldown;
        OnSkillUsed?.Invoke(hand);
        HitCreature();
    }

    private void HitCreature() // kameradan raycast atar, bakılan yaratığı öldürür
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        Creature creature = hit.collider.GetComponentInParent<Creature>();

        if (creature != null)
        {
            creature.Kill();
        }
    }
}

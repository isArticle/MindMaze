using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TorchSkill : MonoBehaviour
{
    public static event Action<Hand> OnSkillUsed;
    public static event Action<Hand, float> OnReadinessChanged;
    public static event Action<Hand, bool> OnTargetInRange;

    [SerializeField] private Hands hands;
    [SerializeField] private ItemData torchItem;
    [SerializeField] private InputActionReference leftHandAction;
    [SerializeField] private InputActionReference rightHandAction;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float range = 4f;
    [Tooltip("Yaratığın içindeyken ışın onu görmez; kameranın bu kadar yakınındaki yaratık da vurulur.")]
    [SerializeField] private float insideRadius = 0.3f;
    [SerializeField] private float durabilityCost = 20f;
    [Tooltip("Her elin bekleme süresi ayrı sayılır.")]
    [SerializeField] private float cooldown = 10f;
    [SerializeField] private LayerMask hitMask = ~0;

    private readonly float[] readyTimes = new float[2];
    private readonly float[] shownReadiness = { -1f, -1f };
    private readonly bool[] shownAim = new bool[2];
    private readonly Collider[] overlapBuffer = new Collider[8];
    private bool isHidden;
    private bool isGameOver;

    private void OnEnable() // sol ve sağ tık tuşlarını açar, saklanmayı dinler
    {
        leftHandAction.action.Enable();
        rightHandAction.action.Enable();
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        GameManager.OnGameOver += HandleGameOver;
        GameManager.OnRespawned += HandleRespawned;
    }

    private void OnDisable() // sol ve sağ tık tuşlarını kapatır, aboneliği bırakır
    {
        leftHandAction.action.Disable();
        rightHandAction.action.Disable();
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
        GameManager.OnGameOver -= HandleGameOver;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void Update() // göstergeyi bildirir; sol tık sol eldeki, sağ tık sağ eldeki meşaleyi kullanır
    {
        if (PauseMenu.IsPaused)
        {
            return;
        }

        ReportReadiness(Hand.Left);
        ReportReadiness(Hand.Right);
        ReportAim(Hand.Left);
        ReportAim(Hand.Right);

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

        if (isGameOver || isHidden || onCooldown || !HoldsLitTorch(hand))
        {
            return;
        }

        hands.SetDurability(hand, hands.GetDurability(hand) - durabilityCost);
        readyTimes[(int)hand] = Time.time + cooldown;
        OnSkillUsed?.Invoke(hand);
        HitCreature();
    }

    private bool HoldsLitTorch(Hand hand) // o elde yanabilen bir meşale var mı
    {
        return hands.Get(hand) == torchItem && hands.GetDurability(hand) > 0f;
    }

    private void ReportReadiness(Hand hand) // o elin yeteneğinin dolma oranını değişince bildirir; kullanılamıyorsa -1
    {
        float readiness = -1f;

        if (!isGameOver && !isHidden && HoldsLitTorch(hand))
        {
            readiness = Mathf.Clamp01(1f - (readyTimes[(int)hand] - Time.time) / cooldown);
        }

        if (readiness != shownReadiness[(int)hand])
        {
            shownReadiness[(int)hand] = readiness;
            OnReadinessChanged?.Invoke(hand, readiness);
        }
    }

    private void ReportAim(Hand hand) // yetenek hazırken menzilde yaratık olup olmadığını değişince bildirir
    {
        bool ready = Time.time >= readyTimes[(int)hand];
        bool aimed = !isGameOver && !isHidden && ready && HoldsLitTorch(hand) && FindTarget() != null;

        if (aimed != shownAim[(int)hand])
        {
            shownAim[(int)hand] = aimed;
            OnTargetInRange?.Invoke(hand, aimed);
        }
    }

    private Creature FindTarget() // iç içe olunan, yoksa bakılan yaratığı verir
    {
        Creature overlapping = FindOverlapping();
        return overlapping != null ? overlapping : FindAhead();
    }

    private void HandleRespawned() // yeniden doğunca meşale savurma tekrar açılır
    {
        isGameOver = false;
    }

    private void HandleGameOver(bool won) // oyun bitince meşale savrulamaz
    {
        isGameOver = true;
    }

    private void HandleHidingChanged(HidingSpot spot) // dolabın içindeyken meşale savrulamaz
    {
        isHidden = spot != null;
    }

    private void HitCreature() // iç içe olunan, yoksa bakılan yaratığı öldürür
    {
        Creature creature = FindTarget();

        if (creature != null)
        {
            creature.Kill();
        }
    }

    private Creature FindOverlapping() // kameranın dibindeki (içinden geçilen) yaratığı verir
    {
        int count = Physics.OverlapSphereNonAlloc(cameraTransform.position, insideRadius, overlapBuffer, hitMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Creature creature = overlapBuffer[i].GetComponentInParent<Creature>();

            if (creature != null)
            {
                return creature;
            }
        }

        return null;
    }

    private Creature FindAhead() // kameradan raycast ile bakılan yaratığı verir
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            return null;
        }

        return hit.collider.GetComponentInParent<Creature>();
    }
}

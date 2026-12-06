using System;
using UnityEngine;

public class WorldItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [Tooltip("{0} tuş, {1} eşyanın adı.")]
    [SerializeField] private string pickupFormat = "{0} - Pick up {1}";
    [Tooltip("{0} tuş, {1} eşyanın adı.")]
    [SerializeField] private string swapFormat = "Hold {0} - Swap for {1}";

    [Tooltip("Bırakılan eşyanın altında zemin en fazla bu kadar aşağıda aranır.")]
    [SerializeField] private float settleDistance = 3f;

    private float durability;
    private Collider body;

    public static event Action<ItemData, Vector3> OnPickedUp;

    public ItemData Item => item;

    private void Awake() // yerdeki eşya tam dayanıklılıkla başlar, collider'ını alır
    {
        durability = item.MaxDurability;
        body = GetComponentInChildren<Collider>();
    }

    public void Settle() // bırakılan eşyayı altındaki zemine oturtur
    {
        Physics.SyncTransforms();
        Bounds bounds = body.bounds;
        float floor = float.MinValue;

        foreach (RaycastHit hit in Physics.RaycastAll(bounds.center, Vector3.down, settleDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (CanRestOn(hit.collider))
            {
                floor = Mathf.Max(floor, hit.point.y);
            }
        }

        if (floor > float.MinValue)
        {
            transform.position += Vector3.up * (floor - bounds.min.y);
        }
    }

    private static bool CanRestOn(Collider surface) // eşya başka eşyanın, yaratığın ya da oyuncunun üstüne oturmaz
    {
        bool isActor = surface.GetComponentInParent<Creature>() != null || surface.GetComponentInParent<CharacterController>() != null;
        return !isActor && surface.GetComponentInParent<WorldItem>() == null;
    }

    public void SetDurability(float value) // elden bırakılan eşyanın kalan dayanıklılığını saklar
    {
        durability = value;
    }

    public string GetPrompt(Hands hands) // boş el varsa "al", eller doluysa "takas" yazısını belirler
    {
        string emptyKeys = Hands.KeyLabel(hands.IsEmpty(Hand.Right), hands.IsEmpty(Hand.Left));

        if (emptyKeys != null)
        {
            return string.Format(pickupFormat, emptyKeys, item.DisplayName);
        }

        return string.Format(swapFormat, Hands.KeyLabel(true, true), item.DisplayName);
    }

    public bool RequiresHold(Hand hand, Hands hands) // o el doluysa takas için tuş basılı tutulur
    {
        return !hands.IsEmpty(hand);
    }

    public void Interact(Hand hand, Hands hands) // el boşsa eşyayı alır, doluysa eldekini buraya bırakıp takas eder
    {
        if (!hands.TryPut(hand, item, durability))
        {
            hands.Swap(hand, item, durability, transform.position);
        }

        OnPickedUp?.Invoke(item, transform.position);
        Destroy(gameObject);
    }
}

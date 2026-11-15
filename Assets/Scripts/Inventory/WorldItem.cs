using UnityEngine;

public class WorldItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [Tooltip("{0} tuş, {1} eşyanın adı.")]
    [SerializeField] private string pickupFormat = "{0} - Pick up {1}";
    [Tooltip("{0} tuş, {1} eşyanın adı.")]
    [SerializeField] private string swapFormat = "Hold {0} - Swap for {1}";

    private float durability;

    public ItemData Item => item;

    private void Awake() // yerdeki eşya tam dayanıklılıkla başlar
    {
        durability = item.MaxDurability;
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

        Destroy(gameObject);
    }
}

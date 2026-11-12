using UnityEngine;

public class WorldItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [Tooltip("{0} tuş, {1} eşyanın adı.")]
    [SerializeField] private string pickupFormat = "{0} - Pick up {1}";
    [SerializeField] private string handsFullPrompt = "Hands full (G to drop)";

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

    public string GetPrompt(Hands hands) // boş ellere göre "al" yazısını belirler
    {
        string keys = Hands.KeyLabel(hands.IsEmpty(Hand.Right), hands.IsEmpty(Hand.Left));

        if (keys == null)
        {
            return handsFullPrompt;
        }

        return string.Format(pickupFormat, keys, item.DisplayName);
    }

    public bool RequiresHold(Hand hand, Hands hands) // eşya almak basılı tutma istemez
    {
        return false;
    }

    public void Interact(Hand hand, Hands hands) // el boşsa eşyayı o ele alır, yerdeki obje yok olur
    {
        if (hands.TryPut(hand, item, durability))
        {
            Destroy(gameObject);
        }
    }
}

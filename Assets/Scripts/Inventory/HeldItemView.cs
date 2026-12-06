using UnityEngine;

public class HeldItemView : MonoBehaviour
{
    [SerializeField] private Hands hands;
    [SerializeField] private Transform leftAnchor;
    [SerializeField] private Transform rightAnchor;

    private readonly GameObject[] models = new GameObject[2];

    private void OnEnable() // el event'ine abone olur
    {
        hands.OnHandChanged += HandleHandChanged;
    }

    private void OnDisable() // event aboneliğini bırakır
    {
        hands.OnHandChanged -= HandleHandChanged;
    }

    private void HandleHandChanged(Hand hand, ItemData item) // eldeki model buradan değişiyor
    {
        int index = (int)hand;

        if (models[index] != null)
        {
            models[index].SetActive(false);
            Destroy(models[index]);
        }

        models[index] = CreateModel(item, AnchorOf(hand));
        BindHeldItem(models[index], hand);
    }

    private void BindHeldItem(GameObject model, Hand hand) // model ele bağlanması gereken bir eşyaysa (meşale, pusula) onu ele bağlar
    {
        if (model != null && model.TryGetComponent(out IHeldItem heldItem))
        {
            heldItem.Bind(hands, hand);
        }
    }

    private Transform AnchorOf(Hand hand) // elin model bağlantı noktasını verir
    {
        return hand == Hand.Left ? leftAnchor : rightAnchor;
    }

    private GameObject CreateModel(ItemData item, Transform anchor) // eşyanın elde görünen modelini oluşturur
    {
        if (item == null || item.HeldPrefab == null)
        {
            return null;
        }

        return Instantiate(item.HeldPrefab, anchor);
    }
}

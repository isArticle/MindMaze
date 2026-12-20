using UnityEngine;

public class HeldItemView : MonoBehaviour
{
    [SerializeField] private Hands hands;
    [SerializeField] private Transform leftAnchor;
    [SerializeField] private Transform rightAnchor;
    [Tooltip("Hap içilirken el bu kadar (kamera uzayında) yüze doğru kalkar.")]
    [SerializeField] private Vector3 consumeOffset = new Vector3(0f, 0.12f, -0.1f);

    private readonly GameObject[] models = new GameObject[2];
    private Vector3 leftRest;
    private Vector3 rightRest;

    private void Awake() // elin dinlenme konumlarını saklar
    {
        leftRest = leftAnchor.localPosition;
        rightRest = rightAnchor.localPosition;
    }

    private void OnEnable() // el event'ine abone olur
    {
        hands.OnHandChanged += HandleHandChanged;
        PillUse.OnHandHoldProgress += HandleConsumeProgress;
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        GameManager.OnRespawned += HandleRespawned;
    }

    private void OnDisable() // event aboneliğini bırakır
    {
        hands.OnHandChanged -= HandleHandChanged;
        PillUse.OnHandHoldProgress -= HandleConsumeProgress;
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void HandleHidingChanged(HidingSpot spot) // dolabın içindeyken iki eldeki eşya da gizlenir (ışık ve yetenekler kapanır), çıkınca geri gelir
    {
        bool visible = spot == null;
        leftAnchor.gameObject.SetActive(visible);
        rightAnchor.gameObject.SetActive(visible);
    }

    private void HandleRespawned() // yeniden doğunca eller (dolapta ölünmüşse bile) tekrar görünür
    {
        HandleHidingChanged(null);
    }

    private void HandleConsumeProgress(Hand hand, float progress) // hap içilirken eldeki hap yüze doğru kalkar
    {
        Vector3 rest = hand == Hand.Left ? leftRest : rightRest;
        AnchorOf(hand).localPosition = rest + consumeOffset * Mathf.Clamp01(progress);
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

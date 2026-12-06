using System;
using UnityEngine;

public class ItemPlate : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData requiredItem;
    [SerializeField] private string label = "Bell";
    [Tooltip("Doğru eşya konunca açılan görüntü.")]
    [SerializeField] private GameObject placedVisual;
    [SerializeField] private GameObject glow;
    [Tooltip("{0} tuş, {1} plakanın adı.")]
    [SerializeField] private string placeFormat = "{0} - Place on the {1} plate";
    [Tooltip("{0} plakanın adı.")]
    [SerializeField] private string plateFormat = "The {0} plate";

    private bool isFilled;

    public event Action<ItemPlate> OnPlaced;
    public event Action<ItemPlate> OnRejected;

    public bool IsFilled => isFilled;

    private void Awake() // plaka boş başlar
    {
        placedVisual.SetActive(false);
        glow.SetActive(false);
    }

    public string GetPrompt(Hands hands) // elde eşya varsa koyma yazısı, yoksa plakanın adı; doluysa yazı yok
    {
        if (isFilled)
        {
            return string.Empty;
        }

        string keys = Hands.KeyLabel(!hands.IsEmpty(Hand.Right), !hands.IsEmpty(Hand.Left));
        return keys == null ? string.Format(plateFormat, label) : string.Format(placeFormat, keys, label);
    }

    public void ForceFill() // eşya aramadan plakayı doldurur (test modu)
    {
        isFilled = true;
        placedVisual.SetActive(true);
        glow.SetActive(true);
    }

    public bool RequiresHold(Hand hand, Hands hands) // eşya tek basışla konur
    {
        return false;
    }

    public void Interact(Hand hand, Hands hands) // doğru eşya konursa plaka yanar, yanlışsa reddeder
    {
        if (isFilled || hands.IsEmpty(hand))
        {
            return;
        }

        if (hands.Get(hand) != requiredItem)
        {
            OnRejected?.Invoke(this);
            return;
        }

        hands.Clear(hand);
        isFilled = true;
        placedVisual.SetActive(true);
        glow.SetActive(true);
        OnPlaced?.Invoke(this);
    }
}

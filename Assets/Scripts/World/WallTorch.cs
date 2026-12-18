using System;
using UnityEngine;

public class WallTorch : MonoBehaviour, IInteractable
{
    public static event Action OnRelit;

    [SerializeField] private ItemData torchItem;
    [Tooltip("Meşalenin yakılabileceği toplam sayı; bitince duvar meşalesi söner.")]
    [SerializeField] private int maxUses = 3;
    [SerializeField] private bool unlimited;
    [Tooltip("Meşale tükenince kapanan alev ve ışık objeleri.")]
    [SerializeField] private GameObject[] burningParts;

    private int usesLeft;

    private void Awake() // kalan kullanım hakkını doldurur
    {
        usesLeft = maxUses;
    }

    public string GetPrompt(Hands hands) // meşaleyi tutan ellere göre yazıyı belirler, elde meşale yoksa yazı çıkmaz
    {
        if (IsSpent)
        {
            return string.Empty;
        }

        string keys = Hands.KeyLabel(HoldsTorch(Hand.Right, hands), HoldsTorch(Hand.Left, hands));

        if (keys == null)
        {
            return string.Empty;
        }

        return string.Format(Localization.Get("prompt_relight"), keys);
    }

    private bool IsSpent => !unlimited && usesLeft <= 0;

    public bool RequiresHold(Hand hand, Hands hands) // o elde meşale varsa çember dolana kadar basılı tutulur
    {
        return !IsSpent && HoldsTorch(hand, hands);
    }

    public void Interact(Hand hand, Hands hands) // o eldeki meşaleyi yakar ve dayanıklılığını doldurur
    {
        if (!IsSpent && HoldsTorch(hand, hands))
        {
            hands.SetDurability(hand, torchItem.MaxDurability);
            OnRelit?.Invoke();
            UseUp();
        }
    }

    private void UseUp() // bir kullanım düşer, hak bitince duvar meşalesi söner
    {
        if (unlimited || --usesLeft > 0)
        {
            return;
        }

        foreach (GameObject part in burningParts)
        {
            part.SetActive(false);
        }
    }

    private bool HoldsTorch(Hand hand, Hands hands) // o elde meşale var mı
    {
        return hands.Get(hand) == torchItem;
    }
}

using System;
using UnityEngine;

public class WallTorch : MonoBehaviour, IInteractable
{
    public static event Action OnRelit;

    [SerializeField] private ItemData torchItem;
    [Tooltip("{0} yerine meşaleyi tutan elin tuşu yazılır.")]
    [SerializeField] private string relightFormat = "Hold {0} - Light torch";

    public string GetPrompt(Hands hands) // meşaleyi tutan ellere göre yazıyı belirler, elde meşale yoksa yazı çıkmaz
    {
        string keys = Hands.KeyLabel(HoldsTorch(Hand.Right, hands), HoldsTorch(Hand.Left, hands));

        if (keys == null)
        {
            return string.Empty;
        }

        return string.Format(relightFormat, keys);
    }

    public bool RequiresHold(Hand hand, Hands hands) // o elde meşale varsa çember dolana kadar basılı tutulur
    {
        return HoldsTorch(hand, hands);
    }

    public void Interact(Hand hand, Hands hands) // o eldeki meşaleyi yakar ve dayanıklılığını doldurur
    {
        if (HoldsTorch(hand, hands))
        {
            hands.SetDurability(hand, torchItem.MaxDurability);
            OnRelit?.Invoke();
        }
    }

    private bool HoldsTorch(Hand hand, Hands hands) // o elde meşale var mı
    {
        return hands.Get(hand) == torchItem;
    }
}

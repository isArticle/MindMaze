using System;
using UnityEngine;

public class PuzzleBrazier : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData torchItem;
    [SerializeField] private string label = "Lamp";
    [SerializeField] private GameObject flame;
    [Tooltip("{0} tuş, {1} mangalın adı.")]
    [SerializeField] private string lightFormat = "{0} - Light the {1}";
    [Tooltip("{0} mangalın adı.")]
    [SerializeField] private string coldFormat = "The {0} is cold. Light it with a burning torch";

    private bool isLit;

    public event Action<PuzzleBrazier> OnTouched;

    public bool IsLit => isLit;

    private void Awake() // mangal sönük başlar
    {
        flame.SetActive(false);
    }

    public string GetPrompt(Hands hands) // yanan meşale tutan ellere göre yazıyı belirler, yanıksa yazı çıkmaz
    {
        if (isLit)
        {
            return string.Empty;
        }

        string keys = Hands.KeyLabel(HoldsLitTorch(Hand.Right, hands), HoldsLitTorch(Hand.Left, hands));

        if (keys == null)
        {
            return string.Format(coldFormat, label);
        }

        return string.Format(lightFormat, keys, label);
    }

    public bool RequiresHold(Hand hand, Hands hands) // mangal tek basışla yanar
    {
        return false;
    }

    public void Interact(Hand hand, Hands hands) // yanan meşaleyle dokunulunca bulmacaya bildirir
    {
        if (!isLit && HoldsLitTorch(hand, hands))
        {
            OnTouched?.Invoke(this);
        }
    }

    public void Ignite() // mangalı yakar
    {
        isLit = true;
        flame.SetActive(true);
    }

    public void Extinguish() // mangalı söndürür
    {
        isLit = false;
        flame.SetActive(false);
    }

    private bool HoldsLitTorch(Hand hand, Hands hands) // o elde yanan (dayanıklılığı olan) meşale var mı
    {
        return hands.Get(hand) == torchItem && hands.GetDurability(hand) > 0f;
    }
}

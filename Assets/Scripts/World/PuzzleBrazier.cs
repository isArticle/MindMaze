using System;
using UnityEngine;

public class PuzzleBrazier : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData torchItem;
    [SerializeField] private string label = "Lamp";
    [SerializeField] private GameObject flame;
    [Tooltip("Notta bu mumu anlatan söz.")]
    [SerializeField] private string clue;

    private bool isLit;

    public event Action<PuzzleBrazier> OnTouched;

    public string Clue => clue;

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
            return string.Format(Localization.Get("prompt_cold"), label);
        }

        return string.Format(Localization.Get("prompt_light"), keys, label);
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

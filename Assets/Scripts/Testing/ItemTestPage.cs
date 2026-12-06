using System.Collections.Generic;
using UnityEngine;

public class ItemTestPage : TestPage
{
    [SerializeField] private Hands hands;
    [SerializeField] private ItemData[] items;

    public override string Title => "Eşya"; // sayfa adı

    protected override void Build(List<TestAction> list) // her eşya için "ver" eylemi, bir de elleri boşaltma ekler
    {
        foreach (ItemData item in items)
        {
            ItemData given = item;
            list.Add(new TestAction("Give " + given.DisplayName, () => Give(given)));
        }

        list.Add(new TestAction("Empty hands", EmptyHands));
    }

    public void Give(ItemData item) // eşyayı boş ele (sağ, sol), el doluysa sağ ele verir
    {
        Hand hand = hands.IsEmpty(Hand.Right) || !hands.IsEmpty(Hand.Left) ? Hand.Right : Hand.Left;
        hands.Clear(hand);
        hands.TryPut(hand, item, item.MaxDurability);
        Report("Given " + item.DisplayName);
    }

    private void EmptyHands() // iki eli de boşaltır
    {
        hands.Clear(Hand.Left);
        hands.Clear(Hand.Right);
        Report("Hands empty");
    }
}

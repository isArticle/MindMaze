using System.Collections.Generic;
using UnityEngine;

public class SealTestPage : TestPage
{
    [SerializeField] private ItemTestPage items;
    [SerializeField] private SealData[] seals;

    public override string Title => "Mühür"; // sayfa adı

    protected override void Build(List<TestAction> list) // her mühürü ele verme ve hepsini yuvalara takma eylemlerini ekler
    {
        foreach (SealData seal in seals)
        {
            SealData given = seal;
            list.Add(new TestAction("Give " + given.DisplayName, () => items.Give(given)));
        }

        list.Add(new TestAction("Place all (finale)", PlaceAll));
    }

    private void PlaceAll() // tüm mühürleri yuvalara takar; asansör açılır
    {
        SealSocket.ForcePlaceAll();
        Report("All seals placed");
    }
}

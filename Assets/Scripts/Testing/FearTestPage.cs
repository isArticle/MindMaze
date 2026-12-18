using System.Collections.Generic;
using UnityEngine;

public class FearTestPage : TestPage
{
    [SerializeField] private PhantomSpawner phantoms;

    public override string Title => "Korku"; // sayfa adı

    protected override void Build(List<TestAction> list) // iki jumpscare türünü şimdi tetikleme eylemlerini ekler
    {
        list.Add(new TestAction("Jumpscare: ahead", () => Scare(0, "ahead")));
        list.Add(new TestAction("Jumpscare: corner", () => Scare(1, "corner")));
    }

    private void Scare(int kind, string label) // seçilen jumpscare'i dener, yer yoksa uyarır
    {
        Report(phantoms.ForceJumpscare(kind) ? "Jumpscare " + label : "No room for " + label + " (stand in a long corridor)");
    }

}

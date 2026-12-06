using System.Collections.Generic;
using UnityEngine;

public class FearTestPage : TestPage
{
    [SerializeField] private PhantomSpawner phantoms;

    public override string Title => "Korku"; // sayfa adı

    protected override void Build(List<TestAction> list) // üç jumpscare türünü ve göz ucu siluetini şimdi tetikleme eylemlerini ekler
    {
        list.Add(new TestAction("Jumpscare: ahead", () => Scare(0, "ahead")));
        list.Add(new TestAction("Jumpscare: corner", () => Scare(1, "corner")));
        list.Add(new TestAction("Jumpscare: behind", () => Scare(2, "behind")));
        list.Add(new TestAction("Silhouette (corner of eye)", Glimpse));
    }

    private void Scare(int kind, string label) // seçilen jumpscare'i dener, yer yoksa uyarır
    {
        Report(phantoms.ForceJumpscare(kind) ? "Jumpscare " + label : "No room for " + label + " (stand in a long corridor)");
    }

    private void Glimpse() // göz ucu siluetini dener, yer yoksa uyarır
    {
        Report(phantoms.ForceGlimpse() ? "Silhouette shown" : "No room for silhouette");
    }
}

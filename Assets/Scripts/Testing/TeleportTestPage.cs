using System.Collections.Generic;
using UnityEngine;

public class TeleportTestPage : TestPage
{
    [SerializeField] private PlayerController controller;
    [SerializeField] private PlayerLook look;
    [SerializeField] private Transform[] points;

    public override string Title => "Işınlanma"; // sayfa adı

    protected override void Build(List<TestAction> list) // her nokta için ışınlanma eylemi ekler
    {
        foreach (Transform point in points)
        {
            Transform target = point;
            list.Add(new TestAction(target.name, () => Go(target)));
        }
    }

    private void Go(Transform point) // oyuncuyu noktaya ışınlar ve noktanın baktığı yöne çevirir
    {
        controller.Teleport(point.position);
        look.Face(point.rotation);
        Report("At " + point.name);
    }
}

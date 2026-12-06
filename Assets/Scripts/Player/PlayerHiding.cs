using System;
using UnityEngine;

public class PlayerHiding : MonoBehaviour
{
    public static event Action<HidingSpot> OnHidingChanged;

    [SerializeField] private PlayerController controller;
    [SerializeField] private PlayerLook look;
    [SerializeField] private CharacterController body;

    private HidingSpot current;

    public bool IsHidden => current != null;

    public void Hide(HidingSpot spot) // oyuncuyu dolabın içine alır, kapıya baktırır, hareketi kapatır
    {
        if (IsHidden)
        {
            return;
        }

        current = spot;
        Physics.IgnoreCollision(body, spot.Body, true);
        controller.SetMovementEnabled(false);
        controller.Teleport(spot.HidePoint.position);
        look.Face(spot.HidePoint.rotation);
        spot.SetOccupied(true);
        OnHidingChanged?.Invoke(spot);
    }

    public void Leave() // oyuncuyu kapının önüne çıkarır ve hareketi açar; yaratık dolabı açınca da bu çalışır
    {
        if (!IsHidden)
        {
            return;
        }

        HidingSpot spot = current;
        current = null;
        controller.Teleport(spot.ExitPoint.position);
        Physics.IgnoreCollision(body, spot.Body, false);
        controller.SetMovementEnabled(true);
        spot.SetOccupied(false);
        OnHidingChanged?.Invoke(null);
    }
}

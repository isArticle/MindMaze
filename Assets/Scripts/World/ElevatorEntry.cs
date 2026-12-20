using System;
using UnityEngine;

public class ElevatorEntry : MonoBehaviour
{
    public static event Action OnPlayerEntered;

    private void OnTriggerEnter(Collider other) // oyuncu kabinin içine girince bildirir
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            OnPlayerEntered?.Invoke();
        }
    }
}

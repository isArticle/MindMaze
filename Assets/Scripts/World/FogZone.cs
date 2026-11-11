using System;
using UnityEngine;

public class FogZone : MonoBehaviour
{
    public static event Action OnPlayerEntered;
    public static event Action OnPlayerExited;

    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other) // oyuncu kareye girince bildirir
    {
        if (other.CompareTag(playerTag))
        {
            OnPlayerEntered?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other) // oyuncu kareden çıkınca bildirir
    {
        if (other.CompareTag(playerTag))
        {
            OnPlayerExited?.Invoke();
        }
    }
}

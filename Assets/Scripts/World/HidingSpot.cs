using UnityEngine;

public class HidingSpot : MonoBehaviour, IInteractable
{
    [Tooltip("Dolabın collider'ı; saklanan oyuncu bununla çarpışmaz.")]
    [SerializeField] private Collider body;
    [Tooltip("Oyuncunun içeride duracağı yer; mavi ok kapıya bakar.")]
    [SerializeField] private Transform hidePoint;
    [Tooltip("Çıkınca duracağı yer, kapının önü.")]
    [SerializeField] private Transform exitPoint;
    [SerializeField] private string hideText = "E / Q - Hide";
    [SerializeField] private string leaveText = "E / Q - Leave";

    private bool isOccupied;

    public Collider Body => body;
    public Transform HidePoint => hidePoint;
    public Transform ExitPoint => exitPoint;

    public string GetPrompt(Hands hands) // içerideyken "çık", dışarıdayken "saklan" yazısı
    {
        return isOccupied ? leaveText : hideText;
    }

    public bool RequiresHold(Hand hand, Hands hands) // tek basış yeter
    {
        return false;
    }

    public void Interact(Hand hand, Hands hands) // oyuncuyu dolaba sokar ya da dışarı çıkarır
    {
        PlayerHiding hiding = hands.GetComponent<PlayerHiding>();

        if (isOccupied)
        {
            hiding.Leave();
            return;
        }

        hiding.Hide(this);
    }

    public void SetOccupied(bool value) // dolabın dolu olup olmadığını saklar
    {
        isOccupied = value;
    }
}

using UnityEngine;

public class ElevatorButton : MonoBehaviour, IInteractable
{
    [SerializeField] private Elevator elevator;
    [Tooltip("{0} tuş.")]
    [SerializeField] private string descendFormat = "{0} - Descend";

    public string GetPrompt(Hands hands) // asansör açıksa iniş yazısını verir, kapalıyken yazı yok
    {
        return elevator.IsOpen ? string.Format(descendFormat, Hands.KeyLabel(true, true)) : string.Empty;
    }

    public bool RequiresHold(Hand hand, Hands hands) // düğme tek basışla çalışır
    {
        return false;
    }

    public void Interact(Hand hand, Hands hands) // asansörü indirir
    {
        elevator.Descend();
    }
}

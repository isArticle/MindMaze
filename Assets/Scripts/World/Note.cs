using System;
using UnityEngine;

public class Note : MonoBehaviour, IInteractable
{
    public static event Action<string> OnRead;

    [Tooltip("LocalizedTexts tablosundaki not anahtarı (note_1 ...).")]
    [SerializeField] private string textKey = "note_1";
    [Tooltip("{0} tuş.")]
    [SerializeField] private string readFormat = "{0} - Read the note";

    public string GetPrompt(Hands hands) // notu okuma yazısını verir
    {
        return string.Format(readFormat, Hands.KeyLabel(true, true));
    }

    public bool RequiresHold(Hand hand, Hands hands) // not tek basışla okunur
    {
        return false;
    }

    public void Interact(Hand hand, Hands hands) // notu okumak için metin anahtarını bildirir
    {
        OnRead?.Invoke(textKey);
    }
}

using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class RotatingStone : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform rotor;
    [SerializeField] private TMP_Text label;
    [SerializeField] private string[] symbols = { "Sun", "Anchor", "Bird", "Pencil" };
    [SerializeField] private int startIndex;
    [SerializeField] private float turnDuration = 0.25f;
    [Tooltip("Her simge adımında rotorun döndüğü açı.")]
    [SerializeField] private float stepAngle = 90f;

    private int current;
    private bool isLocked;

    public event Action<RotatingStone> OnTurned;

    public int Current => current;

    private void Awake() // taş başlangıç simgesiyle başlar
    {
        current = startIndex;
        rotor.localRotation = Quaternion.Euler(0f, stepAngle * current, 0f);
        label.text = symbols[current];
    }

    public string GetPrompt(Hands hands) // kilitli değilse çevirme yazısını verir
    {
        return isLocked ? string.Empty : string.Format(Localization.Get("prompt_turn"), Hands.KeyLabel(true, true));
    }

    public bool RequiresHold(Hand hand, Hands hands) // taş tek basışla döner
    {
        return false;
    }

    public void Interact(Hand hand, Hands hands) // taşı bir sonraki simgeye çevirir
    {
        if (isLocked)
        {
            return;
        }

        current = (current + 1) % symbols.Length;
        label.text = symbols[current];
        StopAllCoroutines();
        StartCoroutine(TurnRoutine());
        OnTurned?.Invoke(this);
    }

    public void SetIndex(int index) // taşı doğrudan istenen simgeye getirir (test modu)
    {
        current = index;
        label.text = symbols[current];
        rotor.localRotation = Quaternion.Euler(0f, stepAngle * current, 0f);
    }

    public void Lock() // bulmaca çözülünce taş kilitlenir
    {
        isLocked = true;
    }

    private IEnumerator TurnRoutine() // taşı yeni açıya doğru yumuşakça döndürür
    {
        Quaternion goal = Quaternion.Euler(0f, stepAngle * current, 0f);

        for (float time = 0f; time < turnDuration; time += Time.deltaTime)
        {
            rotor.localRotation = Quaternion.Slerp(rotor.localRotation, goal, time / turnDuration);
            yield return null;
        }

        rotor.localRotation = goal;
    }
}

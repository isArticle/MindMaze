using System;
using System.Collections.Generic;
using UnityEngine;

public class SealSocket : MonoBehaviour, IInteractable
{
    public static event Action<SealSocket> OnSealPlaced;

    [SerializeField] private SealData requiredSeal;
    [Tooltip("Mühür takılınca açılacak model (kutunun üstündeki kapsül).")]
    [SerializeField] private GameObject placedVisual;

    private static readonly List<SealSocket> all = new List<SealSocket>();

    private bool isFilled;

    public bool IsFilled => isFilled;
    public static int Total => all.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken yuva listesini temizler
    {
        all.Clear();
    }

    public static int CountFilled() // dolu yuva sayısını verir
    {
        int count = 0;

        foreach (SealSocket socket in all)
        {
            if (socket.isFilled)
            {
                count++;
            }
        }

        return count;
    }

    private void OnEnable() // yuva listesine katılır
    {
        all.Add(this);
    }

    private void OnDisable() // yuva listesinden çıkar
    {
        all.Remove(this);
    }

    private void Awake() // yuva boş başlar
    {
        placedVisual.SetActive(false);
    }

    public string GetPrompt(Hands hands) // elde doğru mühür varsa yerleştirme, yoksa gereken mühür yazısı
    {
        if (isFilled)
        {
            return string.Empty;
        }

        string keys = Hands.KeyLabel(HoldsSeal(Hand.Right, hands), HoldsSeal(Hand.Left, hands));

        if (keys == null)
        {
            return string.Format(Localization.Get("prompt_requires"), requiredSeal.DisplayName);
        }

        return string.Format(Localization.Get("prompt_place"), keys, requiredSeal.DisplayName);
    }

    public bool RequiresHold(Hand hand, Hands hands) // o elde mühür varsa çember dolana kadar basılı tutulur
    {
        return !isFilled && HoldsSeal(hand, hands);
    }

    public void Interact(Hand hand, Hands hands) // o eldeki doğru mührü yuvaya takar ve bildirir
    {
        if (isFilled || !HoldsSeal(hand, hands))
        {
            return;
        }

        hands.Clear(hand);
        ForcePlace();
    }

    public static void ForcePlaceAll() // tüm yuvaları dolu sayar (sunum modu)
    {
        foreach (SealSocket socket in all.ToArray())
        {
            socket.ForcePlace();
        }
    }

    private void ForcePlace() // mührü elde aramadan yuvaya takılı sayar (sunum modu)
    {
        if (isFilled)
        {
            return;
        }

        isFilled = true;
        placedVisual.SetActive(true);
        OnSealPlaced?.Invoke(this);
    }

    public bool Accepts(SealData seal) // bu yuva verilen mührü kabul ediyor mu
    {
        return requiredSeal == seal;
    }

    private bool HoldsSeal(Hand hand, Hands hands) // o elde bu yuvanın mührü var mı
    {
        return hands.Get(hand) == requiredSeal;
    }
}

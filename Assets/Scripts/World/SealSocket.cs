using System;
using UnityEngine;

public class SealSocket : MonoBehaviour, IInteractable
{
    public static event Action<SealSocket> OnSealPlaced;

    [SerializeField] private SealData requiredSeal;
    [Tooltip("Mühür takılınca açılacak model (kutunun üstündeki kapsül).")]
    [SerializeField] private GameObject placedVisual;
    [Tooltip("{0} tuş, {1} mührün adı.")]
    [SerializeField] private string placeFormat = "Hold {0} - Place {1}";
    [Tooltip("{0} mührün adı.")]
    [SerializeField] private string missingFormat = "Requires {0}";

    private bool isFilled;

    public bool IsFilled => isFilled;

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
            return string.Format(missingFormat, requiredSeal.DisplayName);
        }

        return string.Format(placeFormat, keys, requiredSeal.DisplayName);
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
        isFilled = true;
        placedVisual.SetActive(true);
        OnSealPlaced?.Invoke(this);
    }

    private bool HoldsSeal(Hand hand, Hands hands) // o elde bu yuvanın mührü var mı
    {
        return hands.Get(hand) == requiredSeal;
    }
}

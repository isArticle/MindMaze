using UnityEngine;

public class Torch : LightSource
{
    [SerializeField] private float drainPerSecond = 2f;
    [Tooltip("Dayanıklılık bu kadar eşit dilime bölünür; her dilimde parlaklık bir kademe düşer.")]
    [SerializeField] private int brightnessSteps = 5;

    private Hands hands;
    private Hand hand;
    private float fullIntensity;

    public override bool RestoresSanity => false;

    protected override void Awake() // tam parlaklığı ışık bileşeninden alır
    {
        base.Awake();
        fullIntensity = LightComponent.intensity;
    }

    public void Bind(Hands owner, Hand heldIn) // meşaleyi tutulduğu ele bağlar, dayanıklılık oradan okunur
    {
        hands = owner;
        hand = heldIn;
    }

    protected override void Update() // yanarken dayanıklılığı azaltır, parlaklığı kademeye göre ayarlar
    {
        if (IsLit)
        {
            float durability = hands.GetDurability(hand);
            hands.SetDurability(hand, durability - drainPerSecond * Time.deltaTime);
            UpdateBrightness();
        }

        base.Update();
    }

    protected override bool ShouldBeLit() // ele bağlıysa ve dayanıklılık varsa yanar
    {
        return hands != null && hands.GetDurability(hand) > 0f;
    }

    private void UpdateBrightness() // meşale parlaklığı buradan 20'lik dilimlerle düşüyor
    {
        float ratio = hands.GetDurability(hand) / hands.Get(hand).MaxDurability;
        float step = Mathf.Ceil(ratio * brightnessSteps);
        LightComponent.intensity = fullIntensity * step / brightnessSteps;
    }
}

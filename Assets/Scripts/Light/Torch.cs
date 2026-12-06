using System;
using System.Collections;
using UnityEngine;

public class Torch : LightSource, IHeldItem
{
    public static event Action OnBurnedOut;

    [SerializeField] private float drainPerSecond = 2f;
    [Tooltip("Dayanıklılık bu kadar eşit dilime bölünür; her dilimde parlaklık bir kademe düşer.")]
    [SerializeField] private int brightnessSteps = 5;
    [Header("Yetenek hamlesi")]
    [SerializeField] private float thrustDistance = 0.4f;
    [SerializeField] private float thrustDuration = 1.5f;
    [Tooltip("Hamlenin ortasında parlaklık bu katsayıyla çarpılır.")]
    [SerializeField] private float thrustBrightness = 3f;

    private Hands hands;
    private Hand hand;
    private float fullIntensity;
    private float flash = 1f;

    public override bool RestoresSanity => false;
    protected override Vector3 WallCheckOrigin => hands != null ? hands.transform.position : Position;

    protected override void Awake() // tam parlaklığı ışık bileşeninden alır
    {
        base.Awake();
        fullIntensity = LightComponent.intensity;
    }

    private void OnEnable() // yetenek event'ine abone olur
    {
        TorchSkill.OnSkillUsed += HandleSkillUsed;
    }

    protected override void OnDisable() // event aboneliğini bırakır, ışığı söndürür
    {
        TorchSkill.OnSkillUsed -= HandleSkillUsed;
        base.OnDisable();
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
            NotifyIfBurnedOut();
        }

        base.Update();
    }

    private void NotifyIfBurnedOut() // yanarken dayanıklılık bittiyse meşalenin söndüğünü bir kez bildirir
    {
        if (hands.GetDurability(hand) <= 0f)
        {
            OnBurnedOut?.Invoke();
        }
    }

    protected override bool ShouldBeLit() // ele bağlıysa ve dayanıklılık varsa yanar
    {
        return hands != null && hands.GetDurability(hand) > 0f;
    }

    private void UpdateBrightness() // meşale parlaklığı buradan 20'lik dilimlerle düşüyor, hamlede parlıyor
    {
        float ratio = hands.GetDurability(hand) / hands.Get(hand).MaxDurability;
        float step = Mathf.Ceil(ratio * brightnessSteps);
        LightComponent.intensity = fullIntensity * step / brightnessSteps * flash;
    }

    private void HandleSkillUsed(Hand usedHand) // bu eldeki meşale kullanıldıysa hamleyi başlatır
    {
        if (hands == null || usedHand != hand)
        {
            return;
        }

        StopAllCoroutines();
        StartCoroutine(ThrustRoutine());
    }

    private IEnumerator ThrustRoutine() // meşale ileri gidip geri gelir, bu sırada parlaklık artar
    {
        Vector3 restPosition = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < thrustDuration)
        {
            elapsed += Time.deltaTime;
            float curve = Mathf.Sin(elapsed / thrustDuration * Mathf.PI);
            transform.localPosition = restPosition + Vector3.forward * thrustDistance * curve;
            flash = Mathf.Lerp(1f, thrustBrightness, curve);
            yield return null;
        }

        transform.localPosition = restPosition;
        flash = 1f;
    }
}

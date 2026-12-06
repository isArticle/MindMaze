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
    [Header("Yetenek göstergesi (alev)")]
    [Tooltip("Yetenek beklerken alevin ve ışığın döndüğü kızıl renk.")]
    [SerializeField] private Color emberColor = new Color(0.8f, 0.12f, 0.04f);
    [Tooltip("Hazırken menzilde yaratık varsa alev ona doğru bu kadar derece eğilir.")]
    [SerializeField] private float leanAngle = 35f;
    [SerializeField] private float leanSpeed = 5f;

    private Hands hands;
    private Hand hand;
    private float fullIntensity;
    private float flash = 1f;
    private float heat = 1f;
    private float lean;
    private bool isAimed;
    private Color baseLightColor;
    private ParticleSystem.MinMaxGradient baseFlameColor;
    private Transform cameraTransform;

    public override bool RestoresSanity => false;
    protected override Vector3 WallCheckOrigin => hands != null ? hands.transform.position : Position;

    protected override void Awake() // tam parlaklığı ışık bileşeninden alır
    {
        base.Awake();
        fullIntensity = LightComponent.intensity;
        baseLightColor = LightComponent.color;
        baseFlameColor = FlameEffect.main.startColor;
        cameraTransform = Camera.main.transform;
    }

    private void OnEnable() // yetenek event'ine abone olur
    {
        TorchSkill.OnSkillUsed += HandleSkillUsed;
        TorchSkill.OnReadinessChanged += HandleReadiness;
        TorchSkill.OnTargetInRange += HandleAim;
    }

    protected override void OnDisable() // event aboneliğini bırakır, ışığı söndürür
    {
        TorchSkill.OnSkillUsed -= HandleSkillUsed;
        TorchSkill.OnReadinessChanged -= HandleReadiness;
        TorchSkill.OnTargetInRange -= HandleAim;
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

        ApplyFlameLook();
        base.Update();
    }

    private void HandleReadiness(Hand usedHand, float readiness) // bu eldeki yeteneğin dolma oranı alevin rengini belirler (-1: kullanılamaz, normal renk)
    {
        if (hands != null && usedHand == hand)
        {
            heat = readiness < 0f ? 1f : readiness;
        }
    }

    private void HandleAim(Hand usedHand, bool aimed) // bu eldeki meşale hazırken menzilde yaratık varsa alev ona eğilir
    {
        if (hands != null && usedHand == hand)
        {
            isAimed = aimed;
        }
    }

    private void ApplyFlameLook() // alevin rengi bekleme süresiyle kızıldan turuncuya döner, hedef varsa yaratığa doğru eğilir
    {
        ParticleSystem.MainModule main = FlameEffect.main;
        main.startColor = heat >= 1f ? baseFlameColor : new ParticleSystem.MinMaxGradient(Color.Lerp(emberColor, baseFlameColor.color, heat));
        LightComponent.color = Color.Lerp(emberColor, baseLightColor, heat);

        lean = Mathf.MoveTowards(lean, isAimed ? 1f : 0f, leanSpeed * Time.deltaTime);
        Vector3 tilted = Vector3.Slerp(Vector3.up, cameraTransform.forward, lean * leanAngle / 90f);
        FlameEffect.transform.rotation = lean > 0f ? Quaternion.FromToRotation(Vector3.up, tilted) : transform.rotation;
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

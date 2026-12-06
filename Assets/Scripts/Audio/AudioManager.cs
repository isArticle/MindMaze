using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Kaynaklar (alt objeler)")]
    [SerializeField] private AudioSource heartbeatSource;
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioSource stingSource;
    [SerializeField] private Health playerHealth;
    [SerializeField] private Hands hands;

    [Header("Kalp atışı")]
    [SerializeField] private float heartbeatStartSanity = 70f;
    [SerializeField] private float heartbeatMinVolume = 0.2f;
    [SerializeField] private float heartbeatMaxVolume = 1f;
    [SerializeField] private float heartbeatMinPitch = 0.8f;
    [SerializeField] private float heartbeatMaxPitch = 1.8f;

    [Header("Oyuncu sesleri (2D)")]
    [SerializeField] private SoundGroup hurt = new SoundGroup(0.9f, 0.06f);
    [SerializeField] private SoundGroup pickUp = new SoundGroup(0.6f, 0.08f);
    [SerializeField] private SoundGroup drop = new SoundGroup(0.6f, 0.08f);
    [SerializeField] private SoundGroup pillSwallow = new SoundGroup(0.8f, 0.05f);
    [SerializeField] private SoundGroup torchSwing = new SoundGroup(0.8f, 0.1f);
    [SerializeField] private SoundGroup torchRelight = new SoundGroup(0.8f, 0.05f);
    [SerializeField] private SoundGroup hideEnter = new SoundGroup(0.7f, 0.05f);
    [SerializeField] private SoundGroup hideExit = new SoundGroup(0.7f, 0.05f);

    [Header("Dünya sesleri (3D)")]
    [SerializeField] private SoundGroup creatureDeath = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup creatureVanish = new SoundGroup(0.8f, 0.05f);
    [SerializeField] private SoundGroup gateMove = new SoundGroup(1f, 0.05f);

    [Header("Jumpscare (2D, yüksek)")]
    [SerializeField] private SoundGroup jumpscare = new SoundGroup(1f, 0.05f);
    [SerializeField] private SoundGroup sealPlaced = new SoundGroup(1f, 0f);
    [Tooltip("Elde mühür varken aralıklı uğultu (yaratıklar da duyar).")]
    [SerializeField] private SoundGroup sealHum = new SoundGroup(0.5f, 0.05f);

    [Header("Oyun sonu (2D)")]
    [SerializeField] private SoundGroup deathSting = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup winSting = new SoundGroup(1f, 0f);

    private void Awake() // oyun bitince dünya sesleri duraklasa da ölüm/kazanma müziği çalabilsin
    {
        stingSource.ignoreListenerPause = true;
    }

    private void OnEnable() // akıl sağlığı ve oyun olayı event'lerine abone olur
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        playerHealth.OnDamaged += HandleDamaged;
        hands.OnHandChanged += HandleHandChanged;
        hands.OnItemDropped += HandleItemDropped;
        PillUse.OnPillConsumed += HandlePillConsumed;
        TorchSkill.OnSkillUsed += HandleSkillUsed;
        WallTorch.OnRelit += HandleRelit;
        Creature.OnKilled += HandleCreatureKilled;
        CreatureSpawner.OnCreatureVanished += HandleCreatureVanished;
        PhantomCreature.OnPhantomVanished += HandleCreatureVanished;
        PhantomCreature.OnJumpscare += HandleJumpscare;
        SealSocket.OnSealPlaced += HandleSealPlaced;
        PlayerNoise.OnSealHum += HandleSealHum;
        MazeGate.OnMoved += HandleGateMoved;
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        GameManager.OnGameOver += HandleGameOver;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        playerHealth.OnDamaged -= HandleDamaged;
        hands.OnHandChanged -= HandleHandChanged;
        hands.OnItemDropped -= HandleItemDropped;
        PillUse.OnPillConsumed -= HandlePillConsumed;
        TorchSkill.OnSkillUsed -= HandleSkillUsed;
        WallTorch.OnRelit -= HandleRelit;
        Creature.OnKilled -= HandleCreatureKilled;
        CreatureSpawner.OnCreatureVanished -= HandleCreatureVanished;
        PhantomCreature.OnPhantomVanished -= HandleCreatureVanished;
        PhantomCreature.OnJumpscare -= HandleJumpscare;
        SealSocket.OnSealPlaced -= HandleSealPlaced;
        PlayerNoise.OnSealHum -= HandleSealHum;
        MazeGate.OnMoved -= HandleGateMoved;
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
        GameManager.OnGameOver -= HandleGameOver;
    }

    private void HandleSanityChanged(float current, float max) // kalp atışının sesi ve hızı burada akıl sağlığına göre değişiyor
    {
        if (current >= heartbeatStartSanity)
        {
            heartbeatSource.Stop();
            return;
        }

        float intensity = 1f - current / heartbeatStartSanity;
        heartbeatSource.volume = Mathf.Lerp(heartbeatMinVolume, heartbeatMaxVolume, intensity);
        heartbeatSource.pitch = Mathf.Lerp(heartbeatMinPitch, heartbeatMaxPitch, intensity);

        if (!heartbeatSource.isPlaying)
        {
            heartbeatSource.Play();
        }
    }

    private void HandleDamaged(float amount) // oyuncu hasar alınca acı sesi çalar
    {
        hurt.Play(effectsSource);
    }

    private void HandleHandChanged(Hand hand, ItemData item) // ele eşya girince alma sesi çalar
    {
        if (item != null)
        {
            pickUp.Play(effectsSource);
        }
    }

    private void HandleItemDropped() // eşya yere bırakılınca bırakma sesi çalar
    {
        drop.Play(effectsSource);
    }

    private void HandlePillConsumed() // hap içilince yutma sesi çalar
    {
        pillSwallow.Play(effectsSource);
    }

    private void HandleSkillUsed(Hand hand) // meşale hamlesinde savurma sesi çalar
    {
        torchSwing.Play(effectsSource);
    }

    private void HandleRelit() // duvar meşalesinde meşale yanınca tutuşma sesi çalar
    {
        torchRelight.Play(effectsSource);
    }

    private void HandleCreatureKilled(Creature creature) // yaratık ölünce çığlığı öldüğü yerde 3D çalar
    {
        creatureDeath.PlayAt(creature.transform.position);
    }

    private void HandleCreatureVanished(Vector3 position) // kaybolan yaratığın ya da bakınca kaybolan hayaletin sesini yerinde 3D çalar
    {
        creatureVanish.PlayAt(position);
    }

    private void HandleJumpscare() // hayalet üstüne atılınca yüksek çığlık çalar
    {
        jumpscare.Play(effectsSource);
    }

    private void HandleSealPlaced(SealSocket socket) // mühür takılınca sesi yuvanın yerinde 3D çalar
    {
        sealPlaced.PlayAt(socket.transform.position);
    }

    private void HandleSealHum() // elde mühür varken uğultuyu çalar
    {
        sealHum.Play(effectsSource);
    }

    private void HandleGateMoved(Vector3 position) // kayan duvar hareket edince sesini yerinde 3D çalar
    {
        gateMove.PlayAt(position);
    }

    private void HandleHidingChanged(HidingSpot spot) // dolaba girerken ve çıkarken kapak sesini çalar
    {
        SoundGroup door = spot != null ? hideEnter : hideExit;
        door.Play(effectsSource);
    }

    private void HandleGameOver(bool won) // dünya donup sesler duraklayınca tek başına kazanma ya da ölüm müziğini çalar
    {
        SoundGroup sting = won ? winSting : deathSting;
        sting.Play(stingSource);
    }
}

using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Kaynaklar (alt objeler)")]
    [SerializeField] private AudioSource heartbeatSource;
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioSource stingSource;
    [SerializeField] private AudioSource breathSource;
    [SerializeField] private Stamina stamina;
    [SerializeField] private Health playerHealth;
    [SerializeField] private Hands hands;

    [Header("Kalp atışı")]
    [SerializeField] private float heartbeatStartSanity = 70f;
    [SerializeField] private float heartbeatMinVolume = 0.2f;
    [SerializeField] private float heartbeatMaxVolume = 1f;
    [SerializeField] private float heartbeatMinPitch = 0.8f;
    [SerializeField] private float heartbeatMaxPitch = 1.8f;

    [Header("Nefes (enerji azalınca)")]
    [SerializeField] private float breathStartStamina = 60f;
    [SerializeField] private float breathMaxVolume = 0.8f;
    [SerializeField] private float breathMinPitch = 0.9f;
    [SerializeField] private float breathMaxPitch = 1.3f;

    [Header("Oyuncu sesleri (2D)")]
    [SerializeField] private SoundGroup hurt = new SoundGroup(0.9f, 0.06f);
    [SerializeField] private SoundGroup pickUp = new SoundGroup(0.6f, 0.08f);
    [SerializeField] private SoundGroup drop = new SoundGroup(0.6f, 0.08f);
    [SerializeField] private SoundGroup pillSwallow = new SoundGroup(0.8f, 0.05f);
    [SerializeField] private SoundGroup torchSwing = new SoundGroup(0.8f, 0.1f);
    [SerializeField] private SoundGroup torchRelight = new SoundGroup(0.8f, 0.05f);
    [SerializeField] private SoundGroup hideEnter = new SoundGroup(0.7f, 0.05f);
    [SerializeField] private SoundGroup hideExit = new SoundGroup(0.7f, 0.05f);
    [SerializeField] private SoundGroup noteOpen = new SoundGroup(0.7f, 0.05f);
    [SerializeField] private SoundGroup skillReady = new SoundGroup(0.7f, 0.03f);

    [Header("Dünya sesleri (3D)")]
    [SerializeField] private SoundGroup creatureDeath = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup creatureVanish = new SoundGroup(0.8f, 0.05f);
    [SerializeField] private SoundGroup gateMove = new SoundGroup(1f, 0.05f);
    [SerializeField] private SoundGroup itemImpact = new SoundGroup(0.8f, 0.1f);
    [SerializeField] private SoundGroup chalkDraw = new SoundGroup(0.6f, 0.1f);
    [SerializeField] private SoundGroup elevatorOpen = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup elevatorDescend = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup nightmareStart = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup puzzleCorrect = new SoundGroup(0.9f, 0.03f);
    [SerializeField] private SoundGroup puzzleWrong = new SoundGroup(0.9f, 0.03f);
    [SerializeField] private SoundGroup puzzleSolved = new SoundGroup(1f, 0f);

    [Header("Jumpscare (2D, yüksek)")]
    [SerializeField] private SoundGroup jumpscare = new SoundGroup(1f, 0.05f);
    [SerializeField] private SoundGroup sealPlaced = new SoundGroup(1f, 0f);
    [Tooltip("Elde mühür varken aralıklı uğultu (yaratıklar da duyar).")]
    [SerializeField] private SoundGroup sealHum = new SoundGroup(0.5f, 0.05f);

    [Header("Oyun sonu (2D)")]
    [SerializeField] private SoundGroup deathSting = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup winSting = new SoundGroup(1f, 0f);

    private readonly float[] lastReadiness = { -1f, -1f };

    private void Awake() // oyun bitince dünya sesleri duraklasa da ölüm/kazanma müziği çalabilsin
    {
        stingSource.ignoreListenerPause = true;
    }

    private void OnEnable() // akıl sağlığı ve oyun olayı event'lerine abone olur
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        playerHealth.OnDamaged += HandleDamaged;

        if (stamina != null)
        {
            stamina.OnStaminaChanged += HandleStaminaChanged;
        }

        hands.OnHandChanged += HandleHandChanged;
        hands.OnItemDropped += HandleItemDropped;
        PillUse.OnPillConsumed += HandlePillConsumed;
        TorchSkill.OnSkillUsed += HandleSkillUsed;
        TorchSkill.OnReadinessChanged += HandleReadiness;
        WallTorch.OnRelit += HandleRelit;
        Creature.OnKilled += HandleCreatureKilled;
        CreatureSpawner.OnCreatureVanished += HandleCreatureVanished;
        PhantomCreature.OnPhantomVanished += HandleCreatureVanished;
        PhantomCreature.OnJumpscare += HandleJumpscare;
        SealSocket.OnSealPlaced += HandleSealPlaced;
        PlayerNoise.OnSealHum += HandleSealHum;
        MazeGate.OnMoved += HandleGateMoved;
        RoomPuzzle.OnProgress += HandlePuzzleProgress;
        NightmareRoom.OnStarted += HandleNightmareStarted;
        Elevator.OnOpened += HandleElevatorOpened;
        WorldItem.OnImpact += HandleItemImpact;
        ChalkUse.OnDrawn += HandleChalkDrawn;
        Elevator.OnDescentStarted += HandleElevatorDescent;
        GameManager.OnRespawned += HandleRespawned;
        Note.OnRead += HandleNoteRead;
        RoomPuzzle.OnMistake += HandlePuzzleMistake;
        RoomPuzzle.OnSolved += HandlePuzzleSolved;
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        GameManager.OnGameOver += HandleGameOver;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        playerHealth.OnDamaged -= HandleDamaged;

        if (stamina != null)
        {
            stamina.OnStaminaChanged -= HandleStaminaChanged;
        }

        hands.OnHandChanged -= HandleHandChanged;
        hands.OnItemDropped -= HandleItemDropped;
        PillUse.OnPillConsumed -= HandlePillConsumed;
        TorchSkill.OnSkillUsed -= HandleSkillUsed;
        TorchSkill.OnReadinessChanged -= HandleReadiness;
        WallTorch.OnRelit -= HandleRelit;
        Creature.OnKilled -= HandleCreatureKilled;
        CreatureSpawner.OnCreatureVanished -= HandleCreatureVanished;
        PhantomCreature.OnPhantomVanished -= HandleCreatureVanished;
        PhantomCreature.OnJumpscare -= HandleJumpscare;
        SealSocket.OnSealPlaced -= HandleSealPlaced;
        PlayerNoise.OnSealHum -= HandleSealHum;
        MazeGate.OnMoved -= HandleGateMoved;
        RoomPuzzle.OnProgress -= HandlePuzzleProgress;
        NightmareRoom.OnStarted -= HandleNightmareStarted;
        Elevator.OnOpened -= HandleElevatorOpened;
        WorldItem.OnImpact -= HandleItemImpact;
        ChalkUse.OnDrawn -= HandleChalkDrawn;
        Elevator.OnDescentStarted -= HandleElevatorDescent;
        GameManager.OnRespawned -= HandleRespawned;
        Note.OnRead -= HandleNoteRead;
        RoomPuzzle.OnMistake -= HandlePuzzleMistake;
        RoomPuzzle.OnSolved -= HandlePuzzleSolved;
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

    private void HandleStaminaChanged(float current, float max) // enerji azaldıkça nefes sesi güçlenir ve hızlanır
    {
        float tiredness = Mathf.InverseLerp(breathStartStamina, 0f, current);

        if (breathSource == null || tiredness <= 0f)
        {
            if (breathSource != null)
            {
                breathSource.Stop();
            }

            return;
        }

        breathSource.volume = breathMaxVolume * tiredness * tiredness;
        breathSource.pitch = Mathf.Lerp(breathMinPitch, breathMaxPitch, tiredness);

        if (!breathSource.isPlaying)
        {
            breathSource.Play();
        }
    }

    private void HandleReadiness(Hand hand, float readiness) // meşale yeteneği dolup hazır olunca kıvılcım sesi çalar
    {
        float previous = lastReadiness[(int)hand];
        lastReadiness[(int)hand] = readiness;

        if (readiness >= 1f && previous >= 0f && previous < 1f)
        {
            skillReady.Play(effectsSource);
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

    private void HandleItemImpact(Vector3 position) // atılan eşya sert çarpınca sesi yerinde 3D çalar
    {
        itemImpact.PlayAt(position);
    }

    private void HandleChalkDrawn(Vector3 position) // tebeşir çizilince sesi yerinde 3D çalar
    {
        chalkDraw.PlayAt(position);
    }

    private void HandleElevatorOpened(Vector3 position) // asansör açılınca sesi yerinde 3D çalar
    {
        elevatorOpen.PlayAt(position);
    }

    private void HandleElevatorDescent() // iniş başlayınca iniş sesini çalar
    {
        elevatorDescend.Play(effectsSource);
    }

    private void HandleRespawned() // yeniden doğunca ölüm müziği durur
    {
        stingSource.Stop();
    }

    private void HandleNightmareStarted(Vector3 position) // kâbus başlayınca sesi odada 3D çalar
    {
        nightmareStart.PlayAt(position);
    }

    private void HandleNoteRead(string key) // not açılınca kağıt sesi çalar
    {
        noteOpen.Play(effectsSource);
    }

    private void HandlePuzzleProgress(Vector3 position) // bulmacada doğru adım atılınca sesi yerinde 3D çalar
    {
        puzzleCorrect.PlayAt(position);
    }

    private void HandlePuzzleMistake(Vector3 position) // bulmacada yanlış hamlede sesi yerinde 3D çalar
    {
        puzzleWrong.PlayAt(position);
    }

    private void HandlePuzzleSolved(RoomPuzzle puzzle) // bulmaca çözülünce sesi odada 3D çalar
    {
        puzzleSolved.PlayAt(puzzle.Anchor);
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

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Kaynaklar (alt objeler)")]
    [SerializeField] private AudioSource heartbeatSource;
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioSource stingSource;
    [Tooltip("ESC menüsü sesi için yankısız, duraklatmadan etkilenmeyen 2D kaynak.")]
    [SerializeField] private AudioSource menuSource;
    [SerializeField] private Stamina stamina;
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
    [SerializeField] private SoundGroup heal = new SoundGroup(0.9f, 0f);
    [SerializeField] private SoundGroup torchSwing = new SoundGroup(0.8f, 0.1f);
    [SerializeField] private SoundGroup torchRelight = new SoundGroup(0.8f, 0.05f);
    [SerializeField] private SoundGroup hideDoor = new SoundGroup(0.7f, 0.05f);
    [SerializeField] private SoundGroup noteOpen = new SoundGroup(0.7f, 0.05f);

    [Header("Dünya sesleri (3D)")]
    [SerializeField] private SoundGroup creatureDeath = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup gateMove = new SoundGroup(1f, 0.05f);
    [SerializeField] private SoundGroup elevatorOpen = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup nightmareStart = new SoundGroup(1f, 0f);
    [SerializeField] private SoundGroup puzzleCorrect = new SoundGroup(0.9f, 0.03f);
    [SerializeField] private SoundGroup puzzleWrong = new SoundGroup(0.9f, 0.03f);
    [SerializeField] private SoundGroup puzzleSolved = new SoundGroup(1f, 0f);

    [Header("Jumpscare (2D, yüksek)")]
    [SerializeField] private SoundGroup jumpscare = new SoundGroup(1f, 0.05f);
    [SerializeField] private SoundGroup sealPlaced = new SoundGroup(1f, 0f);

    [Header("Oyun sonu (2D)")]
    [Tooltip("Ölünce karakterin son nefesi (ölüm başlar başlamaz).")]
    [SerializeField] private SoundGroup exhaustGasp = new SoundGroup(0.8f, 0.04f);
    [SerializeField] private SoundGroup deathBreath = new SoundGroup(0.8f, 0.03f);
    [Tooltip("Ölüm ekranında monitör çizgisi başlayınca çalan tek parça ses: bipler, ardından düz çizgi.")]
    [SerializeField] private SoundGroup deathMonitor = new SoundGroup(0.8f, 0f);
    [Tooltip("Asansörden sonra beyaz ekranda çalan tek nabız bip'i.")]
    [SerializeField] private SoundGroup monitorBeep = new SoundGroup(0.7f, 0f);
    [Tooltip("Asansör inişi bitince beyaz ekranda çalan nabız bip sayısı (ölümün tersi: düzenli atış).")]
    [SerializeField] private int winBeeps = 3;
    [SerializeField] private float winBeepDelay = 1.5f;
    [SerializeField] private float winBeepGap = 2.2f;
    [Tooltip("Son bip'ten sonra kadının \"Welcome back, Alex\" demesine kadar bekleme.")]
    [SerializeField] private float winVoiceDelay = 0.9f;
    [SerializeField] private SoundGroup welcomeVoice = new SoundGroup(0.4f, 0f);
    [Tooltip("Ölünce yeniden doğduğu an ani nefes alma sesi.")]
    [SerializeField] private SoundGroup reviveGasp = new SoundGroup(0.9f, 0f);

    private readonly List<Action> unbinders = new List<Action>();

    private void Awake() // oyun bitince ve menü açıkken dünya sesleri duraklasa da ölüm/kazanma müziği ve menü sesi çalabilsin
    {
        stingSource.ignoreListenerPause = true;
        menuSource.ignoreListenerPause = true;
    }

    private void OnEnable() // akıl sağlığı ve oyun olayı event'lerine abone olur
    {
        Bind<float, float>(h => SanitySystem.OnSanityChanged += h, h => SanitySystem.OnSanityChanged -= h, HandleSanityChanged);
        Bind(h => stamina.OnExhausted += h, h => stamina.OnExhausted -= h, () => exhaustGasp.Play(effectsSource));

        Bind(h => playerHealth.OnDamaged += h, h => playerHealth.OnDamaged -= h, (float amount) => hurt.Play(effectsSource));
        Bind<Hand, ItemData>(h => hands.OnHandChanged += h, h => hands.OnHandChanged -= h, HandleHandChanged);
        Bind(h => hands.OnItemDropped += h, h => hands.OnItemDropped -= h, () => drop.Play(effectsSource));
        Bind(h => PillUse.OnPillConsumed += h, h => PillUse.OnPillConsumed -= h, () => pillSwallow.Play(effectsSource));
        Bind(h => MedkitUse.OnUsed += h, h => MedkitUse.OnUsed -= h, () => heal.Play(effectsSource));
        Bind(h => TorchSkill.OnSkillUsed += h, h => TorchSkill.OnSkillUsed -= h, (Hand hand) => torchSwing.Play(effectsSource));
        Bind(h => WallTorch.OnRelit += h, h => WallTorch.OnRelit -= h, () => torchRelight.Play(effectsSource));
        Bind(h => Creature.OnKilled += h, h => Creature.OnKilled -= h, (Creature c) => creatureDeath.PlayAt(c.transform.position));
        Bind(h => CreatureSpawner.OnCreatureVanished += h, h => CreatureSpawner.OnCreatureVanished -= h, (Vector3 p) => creatureDeath.PlayAt(p));
        Bind(h => PhantomCreature.OnJumpscare += h, h => PhantomCreature.OnJumpscare -= h, () => jumpscare.Play(effectsSource));
        Bind(h => SealSocket.OnSealPlaced += h, h => SealSocket.OnSealPlaced -= h, (SealSocket s) => sealPlaced.PlayAt(s.transform.position));
        Bind(h => MazeGate.OnMoved += h, h => MazeGate.OnMoved -= h, (Vector3 p) => gateMove.PlayAt(p));
        Bind(h => RoomPuzzle.OnProgress += h, h => RoomPuzzle.OnProgress -= h, (Vector3 p) => puzzleCorrect.PlayAt(p));
        Bind(h => RoomPuzzle.OnMistake += h, h => RoomPuzzle.OnMistake -= h, (Vector3 p) => puzzleWrong.PlayAt(p));
        Bind(h => RoomPuzzle.OnSolved += h, h => RoomPuzzle.OnSolved -= h, (RoomPuzzle r) => puzzleSolved.PlayAt(r.Anchor));
        Bind(h => NightmareRoom.OnStarted += h, h => NightmareRoom.OnStarted -= h, (Vector3 p) => nightmareStart.PlayAt(p));
        Bind(h => Elevator.OnOpened += h, h => Elevator.OnOpened -= h, (Vector3 p) => elevatorOpen.PlayAt(p));
        Bind(h => Elevator.OnDescentStarted += h, h => Elevator.OnDescentStarted -= h, HandleDescentStarted);
        Bind(h => GameManager.OnRespawned += h, h => GameManager.OnRespawned -= h, HandleRespawned);
        Bind(h => PauseMenu.OnPauseChanged += h, h => PauseMenu.OnPauseChanged -= h, (bool paused) => noteOpen.Play(menuSource));
        Bind(h => NotePanel.OnReadingChanged += h, h => NotePanel.OnReadingChanged -= h, (bool reading) => noteOpen.Play(effectsSource));
        Bind(h => PlayerHiding.OnHidingChanged += h, h => PlayerHiding.OnHidingChanged -= h, (HidingSpot spot) => hideDoor.Play(effectsSource));
        Bind(h => EcgTrace.OnBegan += h, h => EcgTrace.OnBegan -= h, () => deathMonitor.Play(stingSource));
        Bind(h => GameManager.OnGameOver += h, h => GameManager.OnGameOver -= h, (bool won) => HandleGameOver(won));
    }

    private void HandleDescentStarted() // oyuncu asansöre girince tüm sesler kesilir (müzik kaynağı hariç)
    {
        AudioListener.pause = true;
    }

    private void HandleGameOver(bool won) // ölünce çalan kısa sesleri keser (dünya donarken yarım kalıp doğunca devam etmesinler), kazanınca beyaz ekranda nabız bip'leri başlar (ölümde ölüm sesi monitör düz çizgiye geçince çalar)
    {
        if (won)
        {
            StartCoroutine(WinBeatsRoutine());
            return;
        }

        StopOneShots();
        deathBreath.Play(stingSource);
    }

    private IEnumerator WinBeatsRoutine() // sessizlikten sonra hastane monitörünün düzenli nabız bip'leri çalar (zaman donuk olduğu için gerçek zamanla)
    {
        yield return new WaitForSecondsRealtime(winBeepDelay);

        for (int i = 0; i < winBeeps; i++)
        {
            monitorBeep.Play(stingSource);
            yield return new WaitForSecondsRealtime(i == winBeeps - 1 ? winVoiceDelay : winBeepGap);
        }

        welcomeVoice.Play(stingSource);
    }

    private void HandleRespawned() // monitör sesini keser, yeniden doğunca ani nefes sesi çalar
    {
        stingSource.Stop();
        reviveGasp.Play(stingSource);
    }

    private void StopOneShots() // döngüsüz tüm kaynakları (acı, saldırı, çığlık) durdurur; müzik kaynağı ve döngü sesleri kalır
    {
        foreach (AudioSource each in FindObjectsByType<AudioSource>())
        {
            if (each != stingSource && !each.loop)
            {
                each.Stop();
            }
        }
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        foreach (Action unbind in unbinders)
        {
            unbind();
        }

        unbinders.Clear();
    }

    private void Bind(Action<Action> add, Action<Action> remove, Action handler) // parametresiz event'e abone olur, çıkış yolunu listeler
    {
        add(handler);
        unbinders.Add(() => remove(handler));
    }

    private void Bind<T>(Action<Action<T>> add, Action<Action<T>> remove, Action<T> handler) // tek parametreli event'e abone olur
    {
        add(handler);
        unbinders.Add(() => remove(handler));
    }

    private void Bind<T1, T2>(Action<Action<T1, T2>> add, Action<Action<T1, T2>> remove, Action<T1, T2> handler) // iki parametreli event'e abone olur
    {
        add(handler);
        unbinders.Add(() => remove(handler));
    }

    private void HandleHandChanged(Hand hand, ItemData item) // ele eşya girince alma sesi çalar, el boşalınca ses yok
    {
        if (item != null)
        {
            pickUp.Play(effectsSource);
        }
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
}

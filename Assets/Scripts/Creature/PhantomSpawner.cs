using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class PhantomSpawner : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PhantomCreature phantomPrefab;
    [SerializeField] private CreatureSpawner creatureSpawner;
    [SerializeField] private int poolSize = 2;
    [SerializeField] private LayerMask visionBlockers = ~0;
    [Tooltip("Bu akıl sağlığının altında gerçek yaratıklar gelir; hayaletler ve jumpscare durur.")]
    [SerializeField] private float stopSanity = 40f;

    [Header("Jumpscare")]
    [Tooltip("Akıl sağlığı bunun altına her inişte ilk jumpscare bekleme süresi baştan başlar.")]
    [SerializeField] private float jumpscareStartSanity = 70f;
    [Tooltip("Akıl sağlığı eşiğin altına inince ilk jumpscare bu kadar saniye sonra gelir (70-40 aralığı kısa sürer, bekleme ondan kısa olmalı).")]
    [SerializeField] private float minFirstJumpscareDelay = 12f;
    [SerializeField] private float maxFirstJumpscareDelay = 22f;
    [SerializeField] private float minJumpscareCooldown = 60f;
    [SerializeField] private float maxJumpscareCooldown = 90f;
    [SerializeField] private float retryInterval = 3f;
    [SerializeField] private FrontJumpscare front = new FrontJumpscare();
    [SerializeField] private CornerJumpscare corner = new CornerJumpscare();
    [SerializeField] private TorchOutJumpscare torchOut = new TorchOutJumpscare();

    private ObjectPool<PhantomCreature> pool;
    private float sanity = 100f;
    private float nextJumpscareTime;
    private bool isJumpscareArmed;
    private bool isPlayerHidden;

    private bool CanHallucinate => !isPlayerHidden && sanity >= stopSanity && creatureSpawner.ActiveCount == 0;
    private bool CanJumpscare => isJumpscareArmed && CanHallucinate && Time.time >= nextJumpscareTime;

    private void Awake() // hayalet havuzunu kurar
    {
        pool = new ObjectPool<PhantomCreature>(phantomPrefab, poolSize, transform);
    }

    private void OnEnable() // akıl sağlığı ve meşale sönme event'lerine abone olur, jumpscare döngüsünü başlatır
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        Torch.OnBurnedOut += HandleTorchBurnedOut;
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        StartCoroutine(RepeatRoutine(() => retryInterval, TryTimedJumpscare));
    }

    private void OnDisable() // event aboneliğini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        Torch.OnBurnedOut -= HandleTorchBurnedOut;
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
    }

    private void HandleSanityChanged(float current, float max) // güncel akıl sağlığını kaydeder, eşiğin altına inince jumpscare beklemesini başlatır
    {
        sanity = current;

        bool belowStart = current < jumpscareStartSanity;

        if (belowStart && !isJumpscareArmed)
        {
            nextJumpscareTime = Time.time + Random.Range(minFirstJumpscareDelay, maxFirstJumpscareDelay);
        }

        isJumpscareArmed = belowStart;
    }

    private void HandleHidingChanged(HidingSpot spot) // oyuncu dolaptayken hayalet çıkmaz
    {
        isPlayerHidden = spot != null;
    }

    private IEnumerator RepeatRoutine(Func<float> getDelay, Action attempt) // verilen bekleme süresi kadar bekleyip denemeyi tekrar tekrar çalıştırır
    {
        while (true)
        {
            yield return new WaitForSeconds(getDelay());
            attempt();
        }
    }

    private void TryTimedJumpscare() // bekleme süresi dolunca uygun zamanlı türlerden (arkadan, köşe) birini rastgele dener
    {
        if (CanJumpscare)
        {
            TryJumpscare(TimedTypes());
        }
    }

    private void HandleTorchBurnedOut() // elindeki meşale sönünce bekleme süresi dolmuşsa karanlıkta önünde belirir
    {
        if (CanJumpscare)
        {
            TryJumpscare(new List<JumpscareType> { torchOut });
        }
    }

    private List<JumpscareType> TimedTypes() // zamanla gelen, açık olan jumpscare türlerini karışık sırayla verir
    {
        List<JumpscareType> types = new List<JumpscareType>();

        foreach (JumpscareType type in new JumpscareType[] { front, corner })
        {
            if (type.Enabled)
            {
                types.Insert(Random.Range(0, types.Count + 1), type);
            }
        }

        return types;
    }

    private void TryJumpscare(List<JumpscareType> candidates) // sıradaki türlerden yer bulabilen ilkiyle pusu kurar
    {
        foreach (JumpscareType type in candidates)
        {
            if (type.Enabled && ShowAmbush(type))
            {
                return;
            }
        }
    }

    private bool ShowAmbush(JumpscareType type) // türün yer bulabilirse pusu kurar ve bekleme süresini yeniler
    {
        if (!type.TryFindSpot(playerCamera.transform, visionBlockers, out Vector3 spot))
        {
            return false;
        }

        Take(spot).ShowAmbush(playerCamera.transform, type);
        ResetJumpscareCooldown();
        return true;
    }

    public bool ForceJumpscare(int kind) // test için seçilen jumpscare türünü şimdi dener (0 önünde, 1 köşe); yer bulunamazsa false
    {
        JumpscareType[] types = { front, corner };
        return ShowAmbush(types[kind]);
    }

    private void ResetJumpscareCooldown() // bir sonraki jumpscare'e kadar rastgele bekleme süresi belirler
    {
        nextJumpscareTime = Time.time + Random.Range(minJumpscareCooldown, maxJumpscareCooldown);
    }

    private PhantomCreature Take(Vector3 spot) // havuzdan hayalet çıkarır, kaybolunca geri alınacak şekilde bağlar
    {
        PhantomCreature phantom = pool.Get(spot, Quaternion.identity);
        phantom.OnVanished += HandleVanished;
        return phantom;
    }

    private void HandleVanished(PhantomCreature phantom) // kaybolan hayaleti havuza geri gönderir
    {
        phantom.OnVanished -= HandleVanished;
        pool.Return(phantom);
    }
}

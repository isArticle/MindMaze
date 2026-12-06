using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PhantomSpawner : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PhantomCreature phantomPrefab;
    [SerializeField] private CreatureSpawner creatureSpawner;
    [SerializeField] private int poolSize = 2;
    [SerializeField] private LayerMask visionBlockers = ~0;
    [Tooltip("Bu akıl sağlığının altında gerçek yaratıklar gelir; hayaletler ve jumpscare durur.")]
    [SerializeField] private float stopSanity = 40f;

    [Header("Göz ucu siluetleri (jumpscare'in habercisi)")]
    [SerializeField] private float startSanity = 85f;
    [Tooltip("Bunun altında siluetler durur, sıra jumpscare'e geçer.")]
    [SerializeField] private float glimpseStopSanity = 70f;
    [SerializeField] private float minGlimpseInterval = 15f;
    [SerializeField] private float maxGlimpseInterval = 25f;
    [SerializeField] private float minDistance = 4f;
    [SerializeField] private float maxDistance = 14f;
    [SerializeField] private float minSideAngle = 10f;
    [SerializeField] private float maxSideAngle = 25f;
    [SerializeField] private float wallMargin = 1f;
    [SerializeField] private int maxAttempts = 6;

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
    [SerializeField] private BehindJumpscare behind = new BehindJumpscare();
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

    private void OnEnable() // akıl sağlığı ve meşale sönme event'lerine abone olur, göz ucu ve jumpscare döngülerini başlatır
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        Torch.OnBurnedOut += HandleTorchBurnedOut;
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        StartCoroutine(GlimpseRoutine());
        StartCoroutine(JumpscareRoutine());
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

    private IEnumerator GlimpseRoutine() // sadece 85-70 arasında, seyrek aralıklarla uzakta bir siluet göstermeyi dener
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minGlimpseInterval, maxGlimpseInterval));

            bool inGlimpseRange = sanity < startSanity && sanity >= glimpseStopSanity;

            if (inGlimpseRange && CanHallucinate && TryFindGlimpseSpot(out Vector3 spot))
            {
                Take(spot).ShowGlimpse(playerCamera.transform);
            }
        }
    }

    private IEnumerator JumpscareRoutine() // bekleme süresi dolunca uygun zamanlı türlerden (arkadan, köşe) birini rastgele dener
    {
        WaitForSeconds wait = new WaitForSeconds(retryInterval);

        while (true)
        {
            yield return wait;

            if (CanJumpscare)
            {
                TryJumpscare(TimedTypes());
            }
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

        foreach (JumpscareType type in new JumpscareType[] { front, behind, corner })
        {
            if (type.Enabled)
            {
                types.Insert(Random.Range(0, types.Count + 1), type);
            }
        }

        return types;
    }

    private void TryJumpscare(List<JumpscareType> candidates) // sıradaki türlerden yer bulabilen ilkiyle pusu kurar, bekleme süresini yeniler
    {
        foreach (JumpscareType type in candidates)
        {
            if (type.Enabled && type.TryFindSpot(playerCamera.transform, visionBlockers, out Vector3 spot))
            {
                Take(spot).ShowAmbush(playerCamera.transform, type);
                ResetJumpscareCooldown();
                return;
            }
        }
    }

    public bool ForceJumpscare(int kind) // test için seçilen jumpscare türünü şimdi dener (0 önünde, 1 köşe, 2 arkada); yer bulunamazsa false
    {
        JumpscareType[] types = { front, corner, behind };

        if (!types[kind].TryFindSpot(playerCamera.transform, visionBlockers, out Vector3 spot))
        {
            return false;
        }

        Take(spot).ShowAmbush(playerCamera.transform, types[kind]);
        ResetJumpscareCooldown();
        return true;
    }

    public bool ForceGlimpse() // test için göz ucu siluetini şimdi gösterir; yer bulunamazsa false
    {
        if (!TryFindGlimpseSpot(out Vector3 spot))
        {
            return false;
        }

        Take(spot).ShowGlimpse(playerCamera.transform);
        return true;
    }

    private void ResetJumpscareCooldown() // bir sonraki jumpscare'e kadar rastgele bekleme süresi belirler
    {
        nextJumpscareTime = Time.time + Random.Range(minJumpscareCooldown, maxJumpscareCooldown);
    }

    private bool TryFindGlimpseSpot(out Vector3 spot) // bakışın hafif yanına ışın atar; duvara kadar yeterince boş yer varsa o boşlukta nokta seçer
    {
        Vector3 origin = playerCamera.transform.position;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            float side = Random.Range(minSideAngle, maxSideAngle) * (Random.value < 0.5f ? -1f : 1f);
            Vector3 direction = Quaternion.Euler(0f, side, 0f) * FlatForward();
            float freeDistance = FreeDistance(origin, direction, maxDistance);

            if (freeDistance >= minDistance && TrySample(origin + direction * Random.Range(minDistance, freeDistance), out spot))
            {
                return true;
            }
        }

        spot = Vector3.zero;
        return false;
    }

    private Vector3 FlatForward() // kameranın baktığı yönün yere paralel hali
    {
        return Vector3.ProjectOnPlane(playerCamera.transform.forward, Vector3.up).normalized;
    }

    private float FreeDistance(Vector3 origin, Vector3 direction, float range) // o yönde duvara kadar ne kadar boş yer olduğunu verir
    {
        if (Physics.Raycast(origin, direction, out RaycastHit hit, range, visionBlockers, QueryTriggerInteraction.Ignore))
        {
            return hit.distance - wallMargin;
        }

        return range;
    }

    private bool TrySample(Vector3 desired, out Vector3 spot) // istenen noktaya en yakın yürünebilir zemini bulur
    {
        bool found = NavMesh.SamplePosition(desired, out NavMeshHit hit, 2f, NavMesh.AllAreas);
        spot = hit.position;
        return found;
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

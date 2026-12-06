using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public struct SpawnTier
{
    public float minSanity;
    public int maxCreatures;
    public float speed;
    public float spawnInterval;
}

public class CreatureSpawner : MonoBehaviour
{
    public static event Action<Vector3> OnCreatureVanished;

    [SerializeField] private CreatureSpawnPointFinder spawnPointFinder;
    [SerializeField] private Creature creaturePrefab;
    [SerializeField] private Transform player;
    [SerializeField] private ParticleEffectPool smokeEffect;
    [SerializeField] private int poolSize = 5;
    [SerializeField] private float idleCheckInterval = 1f;
    [Tooltip("Meşaleyle öldürmeden sonra bu kadar saniye yeni yaratık doğmaz.")]
    [SerializeField] private float killRespawnDelay = 20f;
    [Tooltip("Kâbus odasında doğan yaratıkların hızı.")]
    [SerializeField] private float siegeSpeed = 4.5f;
    [SerializeField] private float siegeSampleRadius = 3f;
    [Header("Zorluk ilerlemesi (takılan her anı için)")]
    [SerializeField] private float speedPerMemory = 0.4f;
    [Range(0f, 0.3f)]
    [SerializeField] private float intervalCutPerMemory = 0.12f;
    [Tooltip("Bu kadar anıda bir, yaratık bulunan kademelere bir yaratık daha eklenir.")]
    [SerializeField] private int memoriesPerExtraCreature = 2;
    [Header("Final kovalamacası (asansör açılınca)")]
    [SerializeField] private int finalChaseCount = 4;
    [SerializeField] private float finalChaseGap = 1.5f;
    [Tooltip("Yüksekten alçağa sıralı olmalı. Akıl sağlığı minSanity'nin üstündeyse o kademe geçerlidir. Hız, oyuncunun yürüme hızından fazla olmalı.")]
    [SerializeField] private SpawnTier[] tiers;

    private readonly List<Creature> activeCreatures = new List<Creature>();
    private readonly List<Creature> siegeCreatures = new List<Creature>();

    public int ActiveCount => activeCreatures.Count + siegeCreatures.Count;
    private ObjectPool<Creature> pool;
    private IDamageable playerDamageable;
    private SpawnTier currentTier;
    private float blockedUntil;
    private int memories;

    private float TierSpeed => currentTier.speed + speedPerMemory * memories;
    private int TierMaxCreatures => currentTier.maxCreatures > 0 ? currentTier.maxCreatures + memories / memoriesPerExtraCreature : 0;

    private void Awake() // havuzu kurar, oyuncunun can bileşenini alır
    {
        playerDamageable = player.GetComponent<IDamageable>();
        pool = new ObjectPool<Creature>(creaturePrefab, poolSize, transform);
        currentTier = tiers[0];
    }

    private void OnEnable() // akıl sağlığı event'ine abone olur, doğurma döngüsünü başlatır
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        Creature.OnKilled += HandleCreatureKilled;
        SealSocket.OnSealPlaced += HandleSealPlaced;
        Elevator.OnOpened += HandleElevatorOpened;
        GameManager.OnRespawned += HandleRespawned;
        StartCoroutine(SpawnRoutine());
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        Creature.OnKilled -= HandleCreatureKilled;
        SealSocket.OnSealPlaced -= HandleSealPlaced;
        Elevator.OnOpened -= HandleElevatorOpened;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void HandleSealPlaced(SealSocket socket) // takılan her anı yaratıkları hızlandırır ve sıklaştırır
    {
        memories = SealSocket.CountFilled();

        foreach (Creature creature in activeCreatures)
        {
            creature.SetSpeed(TierSpeed);
        }
    }

    private void HandleElevatorOpened(Vector3 position) // asansör açılınca final kovalamacası başlar
    {
        StartCoroutine(FinalChaseRoutine());
    }

    private void HandleRespawned() // oyuncu base'de yeniden doğunca tüm yaratıklar dumanla kaybolur, kısa süre yenisi doğmaz
    {
        ClearCreatures();
        blockedUntil = Time.time + killRespawnDelay;
    }

    public void ClearCreatures() // sahnedeki tüm yaratıkları dumanla havuza geri gönderir
    {
        foreach (Creature creature in activeCreatures)
        {
            Despawn(creature);
        }

        activeCreatures.Clear();
        EndSiege();
    }

    private IEnumerator FinalChaseRoutine() // oyuncunun uzağında, onu doğrudan kovalayan yaratıklar peş peşe doğar
    {
        for (int i = 0; i < finalChaseCount; i++)
        {
            if (spawnPointFinder.TryFind(player.position, creaturePrefab.Agent.areaMask, out Vector3 point))
            {
                SpawnSiege(point)?.Hunt();
            }

            yield return new WaitForSeconds(finalChaseGap);
        }
    }

    private void HandleCreatureKilled(Creature creature) // meşaleyle öldürülen yaratık dumanla kayboluyor
    {
        if (activeCreatures.Remove(creature))
        {
            blockedUntil = Time.time + killRespawnDelay;
            Despawn(creature);
        }
        else if (siegeCreatures.Remove(creature))
        {
            Despawn(creature);
        }
    }

    public Creature SpawnSiege(Vector3 point) // akıl sağlığından bağımsız (kâbus odası, final) bir yaratık doğurur, doğamazsa null verir
    {
        if (!NavMesh.SamplePosition(point, out NavMeshHit hit, siegeSampleRadius, creaturePrefab.Agent.areaMask))
        {
            return null;
        }

        Vector3 toPlayer = player.position - hit.position;
        toPlayer.y = 0f;
        Creature creature = pool.Get(hit.position, Quaternion.LookRotation(toPlayer));
        creature.Activate(player, playerDamageable, siegeSpeed + speedPerMemory * memories);
        siegeCreatures.Add(creature);
        smokeEffect.Play(hit.position);
        return creature;
    }

    public void EndSiege() // kâbus bitince oradaki yaratıkları dumanla kaybeder
    {
        foreach (Creature creature in siegeCreatures)
        {
            OnCreatureVanished?.Invoke(creature.transform.position);
            Despawn(creature);
        }

        siegeCreatures.Clear();
    }

    private void HandleSanityChanged(float current, float max) // akıl sağlığına göre kademe, hız ve yaratık sayısı burada güncelleniyor
    {
        currentTier = FindTier(current);

        foreach (Creature creature in activeCreatures)
        {
            creature.SetSpeed(TierSpeed);
        }

        DespawnExcess();
    }

    private SpawnTier FindTier(float sanity) // akıl sağlığına uyan kademeyi tablodan bulur
    {
        foreach (SpawnTier tier in tiers)
        {
            if (sanity >= tier.minSanity)
            {
                return tier;
            }
        }

        return tiers[tiers.Length - 1];
    }

    private IEnumerator SpawnRoutine() // kademenin aralığıyla sürekli yaratık doğurmayı dener
    {
        while (true)
        {
            bool canSpawnMore = activeCreatures.Count < TierMaxCreatures && Time.time >= blockedUntil;

            if (canSpawnMore && spawnPointFinder.TryFind(player.position, creaturePrefab.Agent.areaMask, out Vector3 point))
            {
                Spawn(point);
            }

            float wait = canSpawnMore ? currentTier.spawnInterval * (1f - intervalCutPerMemory * memories) : idleCheckInterval;
            yield return new WaitForSeconds(wait);
        }
    }

    private void Spawn(Vector3 point) // havuzdan yaratık çıkarır, duman efektini oynatır
    {
        Vector3 toPlayer = player.position - point;
        toPlayer.y = 0f;

        Creature creature = pool.Get(point, Quaternion.LookRotation(toPlayer));

        creature.Activate(player, playerDamageable, TierSpeed);
        activeCreatures.Add(creature);
        smokeEffect.Play(point);
    }

    private void DespawnExcess() // akıl sağlığı yükselince fazla yaratıkları dumanla havuza gönderir, yok oluşlarını bildirir
    {
        while (activeCreatures.Count > TierMaxCreatures)
        {
            int lastIndex = activeCreatures.Count - 1;
            Creature creature = activeCreatures[lastIndex];

            activeCreatures.RemoveAt(lastIndex);
            OnCreatureVanished?.Invoke(creature.transform.position);
            Despawn(creature);
        }
    }

    private void Despawn(Creature creature) // yaratığın yerinde duman oynatıp havuza geri gönderir
    {
        smokeEffect.Play(creature.transform.position);
        pool.Return(creature);
    }
}

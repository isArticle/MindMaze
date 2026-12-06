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
    [Tooltip("Yüksekten alçağa sıralı olmalı. Akıl sağlığı minSanity'nin üstündeyse o kademe geçerlidir. Hız, oyuncunun yürüme hızından fazla olmalı.")]
    [SerializeField] private SpawnTier[] tiers;

    private readonly List<Creature> activeCreatures = new List<Creature>();
    private readonly List<Creature> siegeCreatures = new List<Creature>();

    public int ActiveCount => activeCreatures.Count + siegeCreatures.Count;
    private ObjectPool<Creature> pool;
    private IDamageable playerDamageable;
    private SpawnTier currentTier;
    private float blockedUntil;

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
        StartCoroutine(SpawnRoutine());
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        Creature.OnKilled -= HandleCreatureKilled;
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

    public void SpawnSiege(Vector3 point) // kâbus odasında akıl sağlığından bağımsız bir yaratık doğurur
    {
        if (!NavMesh.SamplePosition(point, out NavMeshHit hit, siegeSampleRadius, creaturePrefab.Agent.areaMask))
        {
            return;
        }

        Vector3 toPlayer = player.position - hit.position;
        toPlayer.y = 0f;
        Creature creature = pool.Get(hit.position, Quaternion.LookRotation(toPlayer));
        creature.Activate(player, playerDamageable, siegeSpeed);
        siegeCreatures.Add(creature);
        smokeEffect.Play(hit.position);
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
            creature.SetSpeed(currentTier.speed);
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
            bool canSpawnMore = activeCreatures.Count < currentTier.maxCreatures && Time.time >= blockedUntil;

            if (canSpawnMore && spawnPointFinder.TryFind(player.position, creaturePrefab.Agent.areaMask, out Vector3 point))
            {
                Spawn(point);
            }

            float wait = canSpawnMore ? currentTier.spawnInterval : idleCheckInterval;
            yield return new WaitForSeconds(wait);
        }
    }

    private void Spawn(Vector3 point) // havuzdan yaratık çıkarır, duman efektini oynatır
    {
        Vector3 toPlayer = player.position - point;
        toPlayer.y = 0f;

        Creature creature = pool.Get(point, Quaternion.LookRotation(toPlayer));

        creature.Activate(player, playerDamageable, currentTier.speed);
        activeCreatures.Add(creature);
        smokeEffect.Play(point);
    }

    private void DespawnExcess() // akıl sağlığı yükselince fazla yaratıkları dumanla havuza gönderir, yok oluşlarını bildirir
    {
        while (activeCreatures.Count > currentTier.maxCreatures)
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

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct SpawnTier
{
    public float minSanity;
    public int maxCreatures;
    public float speed;
    public float spawnInterval;

    public SpawnTier(float minSanity, int maxCreatures, float speed, float spawnInterval) // kademe satırını değerleriyle oluşturur
    {
        this.minSanity = minSanity;
        this.maxCreatures = maxCreatures;
        this.speed = speed;
        this.spawnInterval = spawnInterval;
    }
}

public class CreatureSpawner : MonoBehaviour
{
    [SerializeField] private CreatureSpawnPointFinder spawnPointFinder;
    [SerializeField] private Creature creaturePrefab;
    [SerializeField] private Transform player;
    [SerializeField] private ParticleEffectPool smokeEffect;
    [SerializeField] private int poolSize = 5;
    [SerializeField] private float idleCheckInterval = 1f;
    [Tooltip("Yüksekten alçağa sıralı olmalı. Akıl sağlığı minSanity'nin üstündeyse o kademe geçerlidir. Hız, oyuncunun yürüme hızından fazla olmalı.")]
    [SerializeField] private SpawnTier[] tiers =
    {
        new SpawnTier(70f, 0, 0f, 0f),
        new SpawnTier(40f, 1, 4f, 8f),
        new SpawnTier(15f, 3, 4.5f, 5f),
        new SpawnTier(0f, 5, 5.5f, 3f),
    };

    private readonly List<Creature> activeCreatures = new List<Creature>();
    private ObjectPool<Creature> pool;
    private IDamageable playerDamageable;
    private SpawnTier currentTier;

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
            Despawn(creature);
        }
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
            bool canSpawnMore = activeCreatures.Count < currentTier.maxCreatures;

            if (canSpawnMore && spawnPointFinder.TryFind(player.position, out Vector3 point))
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

    private void DespawnExcess() // fazla yaratıkları dumanla birlikte havuza geri gönderir
    {
        while (activeCreatures.Count > currentTier.maxCreatures)
        {
            int lastIndex = activeCreatures.Count - 1;
            Creature creature = activeCreatures[lastIndex];

            activeCreatures.RemoveAt(lastIndex);
            Despawn(creature);
        }
    }

    private void Despawn(Creature creature) // yaratığın yerinde duman oynatıp havuza geri gönderir
    {
        smokeEffect.Play(creature.transform.position);
        pool.Return(creature);
    }
}

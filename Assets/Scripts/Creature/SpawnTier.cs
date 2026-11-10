using System;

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

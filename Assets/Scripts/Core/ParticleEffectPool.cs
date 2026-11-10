using System.Collections;
using UnityEngine;

public class ParticleEffectPool : MonoBehaviour
{
    [SerializeField] private ParticleSystem effectPrefab;
    [SerializeField] private int poolSize = 5;

    private ObjectPool<ParticleSystem> pool;

    private void Awake() // efekt havuzunu kurar
    {
        pool = new ObjectPool<ParticleSystem>(effectPrefab, poolSize, transform);
    }

    public void Play(Vector3 position) // efekti verilen noktada oynatır
    {
        ParticleSystem effect = pool.Get(position, Quaternion.identity);
        effect.Play();
        StartCoroutine(ReturnWhenFinished(effect));
    }

    private IEnumerator ReturnWhenFinished(ParticleSystem effect) // efekt bitince havuza geri koyar
    {
        float lifetime = effect.main.duration + effect.main.startLifetime.constantMax;
        yield return new WaitForSeconds(lifetime);
        pool.Return(effect);
    }
}

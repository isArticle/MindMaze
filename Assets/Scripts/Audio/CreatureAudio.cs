using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

public class CreatureAudio : MonoBehaviour
{
    [SerializeField] private Creature creature;
    [SerializeField] private NavMeshAgent agent;
    [Tooltip("Loop çalan ayak sesi kaynağı (CreatureStep sesi buraya konur).")]
    [SerializeField] private AudioSource footstepSource;
    [Tooltip("Hırıltı ve saldırı seslerinin çaldığı 3D kaynak.")]
    [FormerlySerializedAs("growlSource")]
    [SerializeField] private AudioSource voiceSource;
    [SerializeField] private float movingSpeedThreshold = 0.2f;
    [SerializeField] private float minGrowlInterval = 3f;
    [SerializeField] private float maxGrowlInterval = 7f;

    [Header("Sesler")]
    [SerializeField] private SoundGroup growls = new SoundGroup(0.8f, 0.1f);
    [SerializeField] private SoundGroup attacks = new SoundGroup(1f, 0.08f);

    private void OnEnable() // saldırı event'ine abone olur, hırıltı döngüsünü başlatır
    {
        creature.OnAttacked += HandleAttacked;
        StartCoroutine(GrowlRoutine());
    }

    private void OnDisable() // aboneliği bırakır
    {
        creature.OnAttacked -= HandleAttacked;
    }

    private void Update() // yaratık yürüyorsa ayak sesini çalar, durunca keser
    {
        bool isMoving = agent.velocity.magnitude > movingSpeedThreshold;

        if (isMoving && !footstepSource.isPlaying)
        {
            footstepSource.Play();
        }
        else if (!isMoving && footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }

    private void HandleAttacked() // yaratık oyuncuya vurduğu an saldırı sesi çalar
    {
        attacks.Play(voiceSource);
    }

    private IEnumerator GrowlRoutine() // rastgele aralıklarla hırıltılardan birini çalar
    {
        while (true)
        {
            float wait = Random.Range(minGrowlInterval, maxGrowlInterval);
            yield return new WaitForSeconds(wait);
            growls.Play(voiceSource);
        }
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CreatureAudio : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioSource growlSource;
    [SerializeField] private float movingSpeedThreshold = 0.2f;
    [SerializeField] private float minGrowlInterval = 3f;
    [SerializeField] private float maxGrowlInterval = 7f;

    private void OnEnable() // hırıltı döngüsünü başlatır
    {
        StartCoroutine(GrowlRoutine());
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

    private IEnumerator GrowlRoutine() // rastgele aralıklarla hırıltı çalar
    {
        while (true)
        {
            float wait = Random.Range(minGrowlInterval, maxGrowlInterval);
            yield return new WaitForSeconds(wait);
            growlSource.Play();
        }
    }
}

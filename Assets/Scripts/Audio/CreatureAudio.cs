using UnityEngine;
using UnityEngine.AI;

public class CreatureAudio : MonoBehaviour
{
    [SerializeField] private Creature creature;
    [SerializeField] private NavMeshAgent agent;
    [Tooltip("Loop çalan ayak sesi kaynağı (CreatureStep sesi buraya konur).")]
    [SerializeField] private AudioSource footstepSource;
    [Tooltip("Yaratık yürürken ayak sesine eşlik eden rüzgar loop'u (CreatureWind sesi buraya konur).")]
    [SerializeField] private AudioSource windSource;
    [SerializeField] private float windVolume = 1f;
    [Tooltip("Rüzgarın yaratık durunca/yürümeye başlayınca ne kadar hızlı kısılıp açıldığı (ses/sn).")]
    [SerializeField] private float windFadeSpeed = 1.5f;
    [Tooltip("Hırıltı ve saldırı seslerinin çaldığı 3D kaynak.")]
    [SerializeField] private AudioSource voiceSource;
    [SerializeField] private float movingSpeedThreshold = 0.2f;

    [Header("Sesler")]
    [SerializeField] private SoundGroup growls = new SoundGroup(0.8f, 0.1f);
    [SerializeField] private SoundGroup attacks = new SoundGroup(1f, 0.08f);

    private void OnEnable() // saldırı ve doğuş event'lerine abone olur
    {
        creature.OnAttacked += HandleAttacked;
        creature.OnActivated += HandleActivated;
    }

    private void OnDisable() // abonelikleri bırakır
    {
        creature.OnAttacked -= HandleAttacked;
        creature.OnActivated -= HandleActivated;
    }

    private void Update() // yaratık yürüyorsa ayak sesini ve rüzgarı çalar durunca keser
    {
        bool isMoving = agent.velocity.magnitude > movingSpeedThreshold;
        FadeWind(isMoving);

        if (isMoving && !footstepSource.isPlaying)
        {
            footstepSource.Play();
        }
        else if (!isMoving && footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }

    private void FadeWind(bool isMoving) // rüzgar yürürken yumuşakça açılır, durunca yumuşakça kısılıp durur
    {
        if (windSource == null)
        {
            return;
        }

        float goal = isMoving ? windVolume : 0f;
        windSource.volume = Mathf.MoveTowards(windSource.volume, goal, windFadeSpeed * Time.deltaTime);

        if (goal > 0f && !windSource.isPlaying)
        {
            windSource.Play();
        }
        else if (windSource.volume <= 0f && windSource.isPlaying)
        {
            windSource.Stop();
        }
    }

    private void HandleAttacked() // yaratık oyuncuya vurduğu an saldırı sesi çalar
    {
        attacks.Play(voiceSource);
    }

    private void HandleActivated() // yaratık doğduğu an hırıltılardan birini çalar
    {
        growls.Play(voiceSource);
    }
}

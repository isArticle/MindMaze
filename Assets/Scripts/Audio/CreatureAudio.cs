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
    [SerializeField] private CreatureGait gait;
    [Tooltip("Yürürken ve koşarken ayak sesi loop'unun hızı/tonu.")]
    [SerializeField] private float walkStepPitch = 0.85f;
    [SerializeField] private float runStepPitch = 1.35f;
    [SerializeField] private float minGrowlInterval = 3f;
    [SerializeField] private float maxGrowlInterval = 7f;
    [Tooltip("Uyarı çığlığı en sık bu aralıkla çalar (base kapısında art arda bağırmasın).")]
    [SerializeField] private float alertCooldown = 8f;

    [Header("Sesler")]
    [SerializeField] private SoundGroup growls = new SoundGroup(0.8f, 0.1f);
    [SerializeField] private SoundGroup attacks = new SoundGroup(1f, 0.08f);
    [Tooltip("Oyuncuyu görüp kovalamaya başladığı an.")]
    [SerializeField] private SoundGroup alerts = new SoundGroup(1f, 0.08f);
    [Tooltip("Oyuncuyu kaybedip aramaya başladığı an.")]
    [SerializeField] private SoundGroup sniffs = new SoundGroup(0.8f, 0.1f);

    private State previousState;
    private float nextAlertTime;

    private void OnEnable() // saldırı ve state değişimi event'lerine abone olur, hırıltı döngüsünü başlatır
    {
        previousState = null;
        nextAlertTime = 0f;
        creature.OnAttacked += HandleAttacked;
        creature.OnStateChanged += HandleStateChanged;
        StartCoroutine(GrowlRoutine());
    }

    private void OnDisable() // abonelikleri bırakır
    {
        creature.OnAttacked -= HandleAttacked;
        creature.OnStateChanged -= HandleStateChanged;
    }

    private void Update() // yaratık yürüyorsa ayak sesini çalar (koştukça hızlanır), durunca keser
    {
        footstepSource.pitch = Mathf.Lerp(walkStepPitch, runStepPitch, gait.RunBlend);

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

    private void HandleStateChanged(State state) // oyuncuyu yeni görünce uyarı çığlığı, aramaya başlayınca koklama sesi çalar
    {
        bool startedChase = state is ChaseState && !(previousState is AttackState) && !(previousState is ChaseState);

        if (startedChase && Time.time >= nextAlertTime)
        {
            alerts.Play(voiceSource);
            nextAlertTime = Time.time + alertCooldown;
        }
        else if (state is SearchState && !(previousState is SearchState))
        {
            sniffs.Play(voiceSource);
        }

        previousState = state;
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

using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class DeathCameraFall : MonoBehaviour
{
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private SanityCameraEffects sanityEffects;
    [SerializeField] private float fallSeconds = 2.2f;
    [SerializeField] private float dropHeight = 1f;
    [SerializeField] private float sideShift = 0.3f;
    [SerializeField] private float rollDegrees = 55f;
    [SerializeField] private float fovNarrow = 12f;
    [SerializeField] private float riseSeconds = 2.2f;

    private Vector3 restPosition;
    private float baseFov;
    private Coroutine fallRoutine;

    private void Awake() // kameranın durgun konumunu ve görüş açısını kaydeder
    {
        restPosition = transform.localPosition;
        baseFov = virtualCamera.Lens.FieldOfView;
    }

    private void OnEnable() // oyun sonu ve yeniden doğma event'lerine abone olur
    {
        GameManager.OnGameOver += HandleGameOver;
        GameManager.OnRespawned += HandleRespawned;
    }

    private void OnDisable() // abonelikleri bırakır
    {
        GameManager.OnGameOver -= HandleGameOver;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void HandleGameOver(bool won) // ölünce kamera yere düşmeye başlar (kazanmada bir şey yapmaz)
    {
        if (won)
        {
            return;
        }

        SetSanityEffects(false);
        fallRoutine = StartCoroutine(FallRoutine());
    }

    private void HandleRespawned() // yeniden doğunca kamera yavaşça ayağa kalkar (göz açılışıyla birlikte)
    {
        if (fallRoutine != null)
        {
            StopCoroutine(fallRoutine);
        }

        fallRoutine = StartCoroutine(RiseRoutine());
    }

    private IEnumerator RiseRoutine() // düşüşü tersine oynatır, bitince kamerayı yerine koyup akıl sağlığı efektlerini açar
    {
        for (float time = 0f; time < riseSeconds; time += Time.unscaledDeltaTime)
        {
            ApplyFall(1f - Mathf.SmoothStep(0f, 1f, time / riseSeconds));
            yield return null;
        }

        transform.localPosition = restPosition;
        ApplyLens(0f, baseFov);
        SetSanityEffects(true);
        fallRoutine = null;
    }

    private void SetSanityEffects(bool active) // akıl sağlığı kamera efektlerini açıp kapatır (düşüş sırasında kendi yatışımız yazılsın diye)
    {
        if (sanityEffects != null)
        {
            sanityEffects.enabled = active;
        }
    }

    private IEnumerator FallRoutine() // dünya donmuşken gerçek zamanla: kamera hızlanarak düşer, yana yatar, görüş daralır
    {
        for (float time = 0f; time < fallSeconds; time += Time.unscaledDeltaTime)
        {
            ApplyFall(time / fallSeconds);
            yield return null;
        }

        ApplyFall(1f);
    }

    private void ApplyFall(float progress) // düşüşün o anki konumunu, yatışını ve görüş açısını yazar (yer çekimi gibi hızlanır)
    {
        float fall = progress * progress;
        float roll = Mathf.SmoothStep(0f, 1f, progress);
        transform.localPosition = restPosition + new Vector3(sideShift * roll, -dropHeight * fall, 0f);
        ApplyLens(rollDegrees * roll, baseFov - fovNarrow * roll);
    }

    private void ApplyLens(float dutch, float fieldOfView) // sanal kameranın yatma ve görüş açısı buradan değişiyor
    {
        LensSettings lens = virtualCamera.Lens;
        lens.Dutch = dutch;
        lens.FieldOfView = fieldOfView;
        virtualCamera.Lens = lens;
    }
}

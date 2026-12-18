using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static event Action<bool> OnGameOver;
    public static event Action OnRespawned;

    [SerializeField] private Health playerHealth;
    [SerializeField] private Stamina stamina;
    [SerializeField] private SanitySystem sanity;
    [SerializeField] private Hands hands;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private GameObject winScreen;
    [SerializeField] private float restartDelay = 3f;
    [Tooltip("Ölünce base'de doğarken akıl sağlığı bu değere yükselir.")]
    [SerializeField] private float respawnSanity = 60f;

    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    public static bool IsOver { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken oyun bitti durumunu sıfırlar
    {
        IsOver = false;
    }

    private void Awake() // doğuş noktasını saklar, ölüm ve kazanma ekranlarını gizler, zamanı ve sesi normale döndürür
    {
        spawnPosition = playerController.transform.position;
        spawnRotation = playerController.transform.rotation;
        deathScreen.SetActive(false);
        winScreen.SetActive(false);
        SetWorldFrozen(false);
    }

    private void OnEnable() // ölüm ve asansör inişi event'lerine abone olur
    {
        playerHealth.OnDied += HandlePlayerDied;
        Elevator.OnDescended += HandleDescended;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        playerHealth.OnDied -= HandlePlayerDied;
        Elevator.OnDescended -= HandleDescended;
    }

    private void HandlePlayerDied() // oyuncu ölünce elindekileri düşürüp ölüm ekranıyla oyunu bitirir
    {
        hands.DropEverything();
        EndGame(deathScreen, false);
    }

    private void HandleDescended() // asansör inince kazanma ekranıyla oyunu bitirir
    {
        EndGame(winScreen, true);
    }

    private void EndGame(GameObject screen, bool won) // kontrolleri kapatır, dünyayı dondurur, ekranı açar, oyunun bittiğini bildirir
    {
        if (IsOver)
        {
            return;
        }

        IsOver = true;
        SetWorldFrozen(true);
        playerController.SetMovementEnabled(false);
        playerLook.SetLookEnabled(false);
        screen.SetActive(true);
        OnGameOver?.Invoke(won);

        StartCoroutine(FinishAfterDelay(won));
    }

    private void SetWorldFrozen(bool frozen) // zamanı durdurur (yaratıklar, efektler donar) ve tüm sesleri duraklatır; müzik kaynağı bundan etkilenmez
    {
        Time.timeScale = frozen ? 0f : 1f;
        AudioListener.pause = frozen;
    }

    private IEnumerator FinishAfterDelay(bool won) // zaman durmuşken gerçek saniyelerle bekler; kazanınca sahne baştan, ölünce base'de doğma
    {
        yield return new WaitForSecondsRealtime(restartDelay);
        SetWorldFrozen(false);

        if (won)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        Respawn();
    }

    private void Respawn() // oyuncuyu canı ve enerjisiyle base'deki doğuş noktasına koyar; takılan mühürler ve çözülen bulmacalar kalır
    {
        deathScreen.SetActive(false);
        playerHealth.Revive();
        stamina.Refill();
        sanity.Unlock();
        sanity.Restore(respawnSanity);
        playerController.Teleport(spawnPosition);
        playerLook.Face(spawnRotation);
        playerController.SetMovementEnabled(true);
        playerLook.SetLookEnabled(true);
        IsOver = false;
        OnRespawned?.Invoke();
    }
}

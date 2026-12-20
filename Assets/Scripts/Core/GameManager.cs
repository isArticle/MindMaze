using System;
using System.Collections;
using UnityEngine;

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
    [Tooltip("Asansör inişinden sonra beyaz ekranda nabız sesi bu kadar çalar, sonra ana menüye dönülür.")]
    [SerializeField] private float winFinishSeconds = 12.5f;
    [SerializeField] private int menuSceneIndex = 0;
    [Tooltip("Ölünce monitör nabız atıp düz çizgiye geçer, o kadar beklenir.")]
    [SerializeField] private float deathScreenSeconds = 9.5f;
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

    private void Awake() // doğuş noktasını saklar, ölüm ekranını gizler, zamanı ve sesi normale döndürür, sahne yeniden yüklenince oyun bitti durumunu sıfırlar
    {
        IsOver = false;
        spawnPosition = playerController.transform.position;
        spawnRotation = playerController.transform.rotation;
        deathScreen.SetActive(false);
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

    private void HandleDescended() // asansör inince (ekran zaten beyaz) ekran açmadan oyunu bitirir
    {
        EndGame(null, true);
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

        if (screen != null)
        {
            screen.SetActive(true);
        }

        OnGameOver?.Invoke(won);

        StartCoroutine(FinishAfterDelay(won));
    }

    private void SetWorldFrozen(bool frozen) // zamanı durdurur (yaratıklar, efektler donar) ve tüm sesleri duraklatır; müzik kaynağı bundan etkilenmez
    {
        Time.timeScale = frozen ? 0f : 1f;
        AudioListener.pause = frozen;
    }

    private IEnumerator FinishAfterDelay(bool won) // zaman durmuşken gerçek saniyelerle bekler; kazanınca ana menü (ses ve zaman menüde açılır, yoksa donmuş yaratık sesleri sahne yüklenirken sızar), ölünce base'de doğma
    {
        yield return new WaitForSecondsRealtime(won ? winFinishSeconds : deathScreenSeconds);

        if (won)
        {
            SceneFader.Load(menuSceneIndex);
            yield break;
        }

        Respawn();
        SetWorldFrozen(false);
    }

    private void Respawn() // ölüm ekranını göz açılışıyla kendi kapatır (EyelidScreen); oyuncuyu canı ve enerjisiyle base'deki doğuş noktasına koyar; takılan mühürler ve çözülen bulmacalar kalır
    {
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

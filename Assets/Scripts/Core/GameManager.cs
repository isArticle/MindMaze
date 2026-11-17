using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static event Action<bool> OnGameOver;

    [SerializeField] private Health playerHealth;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private GameObject winScreen;
    [Tooltip("Hepsi dolunca oyun kazanılır.")]
    [SerializeField] private SealSocket[] sockets;
    [SerializeField] private float restartDelay = 3f;

    private bool isOver;

    private void Awake() // oyun başında ölüm ve kazanma ekranlarını gizler, zamanı ve sesi normale döndürür
    {
        deathScreen.SetActive(false);
        winScreen.SetActive(false);
        SetWorldFrozen(false);
    }

    private void OnEnable() // ölüm ve mühür event'lerine abone olur
    {
        playerHealth.OnDied += HandlePlayerDied;
        SealSocket.OnSealPlaced += HandleSealPlaced;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        playerHealth.OnDied -= HandlePlayerDied;
        SealSocket.OnSealPlaced -= HandleSealPlaced;
    }

    private void HandlePlayerDied() // oyuncu ölünce ölüm ekranıyla oyunu bitirir
    {
        EndGame(deathScreen, false);
    }

    private void HandleSealPlaced(SealSocket socket) // tüm yuvalar dolduysa kazanma ekranıyla oyunu bitirir
    {
        foreach (SealSocket each in sockets)
        {
            if (!each.IsFilled)
            {
                return;
            }
        }

        EndGame(winScreen, true);
    }

    private void EndGame(GameObject screen, bool won) // kontrolleri kapatır, dünyayı dondurur, ekranı açar, oyunun bittiğini bildirir, sahneyi yeniden başlatır
    {
        if (isOver)
        {
            return;
        }

        isOver = true;
        SetWorldFrozen(true);
        playerController.SetMovementEnabled(false);
        playerLook.SetLookEnabled(false);
        screen.SetActive(true);
        OnGameOver?.Invoke(won);

        StartCoroutine(RestartAfterDelay());
    }

    private void SetWorldFrozen(bool frozen) // zamanı durdurur (yaratıklar, efektler donar) ve tüm sesleri duraklatır; müzik kaynağı bundan etkilenmez
    {
        Time.timeScale = frozen ? 0f : 1f;
        AudioListener.pause = frozen;
    }

    private IEnumerator RestartAfterDelay() // zaman durmuşken gerçek saniyelerle bekleyip sahneyi yeniden yükler
    {
        yield return new WaitForSecondsRealtime(restartDelay);
        SetWorldFrozen(false);

        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }
}

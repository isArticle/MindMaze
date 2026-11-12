using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private GameObject winScreen;
    [Tooltip("Hepsi dolunca oyun kazanılır.")]
    [SerializeField] private SealSocket[] sockets;
    [SerializeField] private float restartDelay = 3f;

    private void Awake() // oyun başında ölüm ve kazanma ekranlarını gizler
    {
        deathScreen.SetActive(false);
        winScreen.SetActive(false);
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
        EndGame(deathScreen);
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

        EndGame(winScreen);
    }

    private void EndGame(GameObject screen) // kontrolleri kapatır, ekranı açar, sahneyi yeniden başlatır
    {
        playerController.SetMovementEnabled(false);
        playerLook.SetLookEnabled(false);
        screen.SetActive(true);

        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay() // birkaç saniye bekleyip sahneyi yeniden yükler
    {
        yield return new WaitForSeconds(restartDelay);

        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }
}

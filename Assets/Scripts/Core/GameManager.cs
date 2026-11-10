using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private float restartDelay = 3f;

    private void Awake() // oyun başında ölüm ekranını gizler
    {
        deathScreen.SetActive(false);
    }

    private void OnEnable() // oyuncunun ölüm event'ine abone olur
    {
        playerHealth.OnDied += HandlePlayerDied;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        playerHealth.OnDied -= HandlePlayerDied;
    }

    private void HandlePlayerDied() // oyuncu ölünce kontrolleri kapatır, "Öldün" ekranını açar
    {
        playerController.SetMovementEnabled(false);
        playerLook.SetLookEnabled(false);
        deathScreen.SetActive(true);

        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay() // birkaç saniye bekleyip sahneyi yeniden yükler
    {
        yield return new WaitForSeconds(restartDelay);

        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button languageButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private string gameScene = "PrototypeScene";

    private void Awake() // menüde zaman akar, ses açık, imleç serbest
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnEnable() // düğmelere abone olur
    {
        playButton.onClick.AddListener(Play);
        languageButton.onClick.AddListener(ToggleLanguage);
        quitButton.onClick.AddListener(Quit);
    }

    private void OnDisable() // düğme aboneliklerini bırakır
    {
        playButton.onClick.RemoveListener(Play);
        languageButton.onClick.RemoveListener(ToggleLanguage);
        quitButton.onClick.RemoveListener(Quit);
    }

    private void Play() // oyun sahnesini yükler
    {
        SceneManager.LoadScene(gameScene);
    }

    private void ToggleLanguage() // dili İngilizce ve Türkçe arasında değiştirir
    {
        Localization.SetLanguage(Localization.Current == Language.English ? Language.Turkish : Language.English);
    }

    private void Quit() // oyundan çıkar (editörde oynatmayı durdurur)
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

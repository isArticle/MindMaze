using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject book;
    [SerializeField] private PlayerController controller;
    [SerializeField] private PlayerLook look;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private Slider effectsSlider;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button languageButton;
    [SerializeField] private Button classicButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private TMP_Text classicLabel;
    [SerializeField] private TMP_Text bestLabel;

    private bool isOpen;
    private bool isGameOver;
    private bool isHidden;

    public static event Action<bool> OnPausedChanged;

    public static bool IsPaused { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken duraklatma durumunu sıfırlar
    {
        IsPaused = false;
    }

    private void Awake() // defter kapalı başlar
    {
        book.SetActive(false);
    }

    private void OnEnable() // oyun sonu, saklanma ve dil olaylarına, düğmelere ve kaydırıcılara abone olur
    {
        GameManager.OnGameOver += HandleGameOver;
        GameManager.OnRespawned += HandleRespawned;
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        Localization.OnLanguageChanged += RefreshLabels;
        GameSettings.OnChanged += RefreshLabels;
        resumeButton.onClick.AddListener(Close);
        languageButton.onClick.AddListener(ToggleLanguage);
        classicButton.onClick.AddListener(ToggleClassicHud);
        quitButton.onClick.AddListener(Quit);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        sensitivitySlider.onValueChanged.AddListener(GameSettings.SetMouseSensitivity);
        volumeSlider.onValueChanged.AddListener(GameSettings.SetMasterVolume);
        brightnessSlider.onValueChanged.AddListener(GameSettings.SetBrightness);
        effectsSlider.onValueChanged.AddListener(GameSettings.SetCameraEffects);
    }

    private void OnDisable() // abonelikleri bırakır
    {
        GameManager.OnGameOver -= HandleGameOver;
        GameManager.OnRespawned -= HandleRespawned;
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
        Localization.OnLanguageChanged -= RefreshLabels;
        GameSettings.OnChanged -= RefreshLabels;
        resumeButton.onClick.RemoveListener(Close);
        languageButton.onClick.RemoveListener(ToggleLanguage);
        classicButton.onClick.RemoveListener(ToggleClassicHud);
        quitButton.onClick.RemoveListener(Quit);
        mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        sensitivitySlider.onValueChanged.RemoveListener(GameSettings.SetMouseSensitivity);
        volumeSlider.onValueChanged.RemoveListener(GameSettings.SetMasterVolume);
        brightnessSlider.onValueChanged.RemoveListener(GameSettings.SetBrightness);
        effectsSlider.onValueChanged.RemoveListener(GameSettings.SetCameraEffects);
    }

    private void Update() // ESC defteri açıp kapatır
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !isGameOver)
        {
            if (isOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }
    }

    private void HandleGameOver(bool won) // oyun bitince menü açılamaz, açıksa kapanır
    {
        isGameOver = true;

        if (isOpen)
        {
            Close();
        }
    }

    private void HandleRespawned() // yeniden doğunca menü tekrar açılabilir
    {
        isGameOver = false;
    }

    private void HandleHidingChanged(HidingSpot spot) // dolaptayken menü kapanınca hareket geri açılmaz
    {
        isHidden = spot != null;
    }

    private void Open() // oyunu durdurur, imleci açar, ayarları kaydırıcılara yazar, defteri gösterir
    {
        isOpen = true;
        IsPaused = true;
        sensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
        volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        brightnessSlider.SetValueWithoutNotify(GameSettings.Brightness);
        effectsSlider.SetValueWithoutNotify(GameSettings.CameraEffects);
        RefreshLabels();

        book.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
        look.SetLookEnabled(false);
        controller.SetMovementEnabled(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        OnPausedChanged?.Invoke(true);
    }

    private void Close() // defteri kapatır, oyunu ve kontrolleri geri verir
    {
        isOpen = false;
        IsPaused = false;
        book.SetActive(false);

        if (!isGameOver)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            look.SetLookEnabled(true);
            controller.SetMovementEnabled(!isHidden);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        OnPausedChanged?.Invoke(false);
    }

    private void ToggleLanguage() // dili İngilizce ve Türkçe arasında değiştirir
    {
        Localization.SetLanguage(Localization.Current == Language.English ? Language.Turkish : Language.English);
    }

    private void ToggleClassicHud() // eski arayüzü açıp kapatır
    {
        GameSettings.SetClassicHud(!GameSettings.ClassicHud);
    }

    private void ReturnToMainMenu() // ilk sahneyi yükler (ana menü sahnesi eklenince orası olur; şimdilik oyun baştan başlar)
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(0);
    }

    private void Quit() // oyundan çıkar (editörde oynatmayı durdurur)
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void RefreshLabels() // değişen yazıları (Classic HUD durumu, en iyi süre) seçili dile göre yeniler
    {
        string state = GameSettings.ClassicHud ? Localization.Get("menu_on") : Localization.Get("menu_off");
        classicLabel.text = Localization.Get("menu_classic") + ": " + state;
        float best = RunTimer.BestTime;
        bestLabel.text = best > 0f ? Localization.Get("menu_best") + " " + RunTimer.Format(best) : string.Empty;
    }
}

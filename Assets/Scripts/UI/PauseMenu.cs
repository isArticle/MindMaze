using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject book;
    [SerializeField] private PlayerController controller;
    [SerializeField] private PlayerLook look;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button mainMenuButton;

    private bool isOpen;
    private bool isHidden;

    public static event Action<bool> OnPauseChanged;

    public static bool IsPaused { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken duraklatma durumunu sıfırlar
    {
        IsPaused = false;
    }

    private void Awake() // defter kapalı başlar, duraklatma durumu sıfırlanır (menüden dönerken eski sahnenin değeri kalmasın)
    {
        IsPaused = false;
        book.SetActive(false);
    }

    private void OnEnable() // oyun sonu, saklanma olaylarına, düğmelere ve kaydırıcılara abone olur
    {
        GameManager.OnGameOver += HandleGameOver;
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        resumeButton.onClick.AddListener(Close);
        quitButton.onClick.AddListener(Quit);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        sensitivitySlider.onValueChanged.AddListener(GameSettings.SetMouseSensitivity);
        volumeSlider.onValueChanged.AddListener(GameSettings.SetMasterVolume);
        brightnessSlider.onValueChanged.AddListener(GameSettings.SetBrightness);
    }

    private void OnDisable() // abonelikleri bırakır
    {
        GameManager.OnGameOver -= HandleGameOver;
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
        resumeButton.onClick.RemoveListener(Close);
        quitButton.onClick.RemoveListener(Quit);
        mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        sensitivitySlider.onValueChanged.RemoveListener(GameSettings.SetMouseSensitivity);
        volumeSlider.onValueChanged.RemoveListener(GameSettings.SetMasterVolume);
        brightnessSlider.onValueChanged.RemoveListener(GameSettings.SetBrightness);
    }

    private void Update() // ESC defteri açıp kapatır
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !GameManager.IsOver && !SceneFader.IsLoading)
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
        if (isOpen)
        {
            Close();
        }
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

        book.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
        look.SetLookEnabled(false);
        controller.SetMovementEnabled(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        OnPauseChanged?.Invoke(true);
    }

    private void Close() // defteri kapatır, oyunu ve kontrolleri geri verir
    {
        isOpen = false;
        IsPaused = false;
        book.SetActive(false);

        if (!GameManager.IsOver)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            look.SetLookEnabled(!Elevator.IsDescending);
            controller.SetMovementEnabled(!isHidden && !Elevator.IsDescending);
            OnPauseChanged?.Invoke(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void ReturnToMainMenu() // ana menü sahnesini kararıp açılarak yükler; menü açık ve oyun donuk kalır (yeni sahnenin Awake'i hepsini sıfırlar)
    {
        AudioListener.pause = true;
        SceneFader.Load(0);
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

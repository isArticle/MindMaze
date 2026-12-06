using System;
using UnityEngine;

public static class GameSettings
{
    private const string ClassicHudKey = "classicHud";
    private const string SensitivityKey = "mouseSensitivity";
    private const string VolumeKey = "masterVolume";
    private const string BrightnessKey = "brightness";
    private const string EffectsKey = "cameraEffects";

    private static bool classicHud;
    private static float sensitivity = 1f;
    private static float volume = 1f;
    private static float brightness;
    private static float effects = 1f;
    private static bool isLoaded;

    public static event Action OnChanged;

    public static bool ClassicHud => Read(() => classicHud); // eski bar ve yazılı arayüz açık mı
    public static float MouseSensitivity => Read(() => sensitivity); // fare hassasiyet çarpanı (1 = normal)
    public static float MasterVolume => Read(() => volume); // genel ses seviyesi (0-1)
    public static float Brightness => Read(() => brightness); // parlaklık ayarı (-1 ile 1 arası, ekran pozlaması)
    public static float CameraEffects => Read(() => effects); // kamera sallanma ve titreme efektlerinin gücü (0-1)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken ayarları yeniden okutur
    {
        isLoaded = false;
    }

    public static void SetClassicHud(bool value) // eski arayüzü açıp kapatır
    {
        Load();
        classicHud = value;
        PlayerPrefs.SetInt(ClassicHudKey, value ? 1 : 0);
        OnChanged?.Invoke();
    }

    public static void SetMouseSensitivity(float value) // fare hassasiyetini değiştirir
    {
        Load();
        sensitivity = value;
        PlayerPrefs.SetFloat(SensitivityKey, value);
        OnChanged?.Invoke();
    }

    public static void SetMasterVolume(float value) // genel ses seviyesini değiştirir
    {
        Load();
        volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
        OnChanged?.Invoke();
    }

    public static void SetBrightness(float value) // parlaklığı değiştirir
    {
        Load();
        brightness = value;
        PlayerPrefs.SetFloat(BrightnessKey, value);
        OnChanged?.Invoke();
    }

    public static void SetCameraEffects(float value) // kamera efektlerinin gücünü değiştirir
    {
        Load();
        effects = value;
        PlayerPrefs.SetFloat(EffectsKey, value);
        OnChanged?.Invoke();
    }

    private static T Read<T>(Func<T> getter) // ayarlar yüklenmediyse yükleyip değeri verir
    {
        Load();
        return getter();
    }

    private static void Load() // ayarları kayıttan ilk çağrıda okur
    {
        if (isLoaded)
        {
            return;
        }

        classicHud = PlayerPrefs.GetInt(ClassicHudKey, 0) == 1;
        sensitivity = PlayerPrefs.GetFloat(SensitivityKey, 1f);
        volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        brightness = PlayerPrefs.GetFloat(BrightnessKey, 0f);
        effects = PlayerPrefs.GetFloat(EffectsKey, 1f);
        isLoaded = true;
    }
}

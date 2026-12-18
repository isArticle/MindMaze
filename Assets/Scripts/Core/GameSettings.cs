using System;
using UnityEngine;

public static class GameSettings
{
    private const string SensitivityKey = "mouseSensitivity";
    private const string VolumeKey = "masterVolume";
    private const string BrightnessKey = "brightness";
    private const string EffectsKey = "cameraEffects";

    private static float sensitivity = 1f;
    private static float volume = 1f;
    private static float brightness;
    private static float effects = 1f;
    private static bool isLoaded;

    public static event Action OnChanged;

    public static float MouseSensitivity { get { Load(); return sensitivity; } } // fare hassasiyet çarpanı (1 = normal)
    public static float MasterVolume { get { Load(); return volume; } } // genel ses seviyesi (0-1)
    public static float Brightness { get { Load(); return brightness; } } // parlaklık ayarı (-1 ile 1 arası, ekran pozlaması)
    public static float CameraEffects { get { Load(); return effects; } } // kamera sallanma ve titreme efektlerinin gücü (0-1)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken ayarları yeniden okutur
    {
        isLoaded = false;
    }

    public static void SetMouseSensitivity(float value) // fare hassasiyetini değiştirir
    {
        Set(ref sensitivity, SensitivityKey, value);
    }

    public static void SetMasterVolume(float value) // genel ses seviyesini değiştirir
    {
        Set(ref volume, VolumeKey, value);
    }

    public static void SetBrightness(float value) // parlaklığı değiştirir
    {
        Set(ref brightness, BrightnessKey, value);
    }

    public static void SetCameraEffects(float value) // kamera efektlerinin gücünü değiştirir
    {
        Set(ref effects, EffectsKey, value);
    }

    private static void Set(ref float field, string key, float value) // ayarı değiştirir, kaydeder ve bildirir
    {
        Load();
        field = value;
        PlayerPrefs.SetFloat(key, value);
        OnChanged?.Invoke();
    }

    private static void Load() // ayarları kayıttan ilk çağrıda okur
    {
        if (isLoaded)
        {
            return;
        }

        sensitivity = PlayerPrefs.GetFloat(SensitivityKey, 1f);
        volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        brightness = PlayerPrefs.GetFloat(BrightnessKey, 0f);
        effects = PlayerPrefs.GetFloat(EffectsKey, 1f);
        isLoaded = true;
    }
}

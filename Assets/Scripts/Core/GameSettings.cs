using System;
using UnityEngine;

public static class GameSettings
{
    private const string ClassicHudKey = "classicHud";

    private static bool classicHud;
    private static bool isLoaded;

    public static event Action OnChanged;

    public static bool ClassicHud // eski bar ve yazılı arayüz açık mı, ilk çağrıda kayıttan okur
    {
        get
        {
            if (!isLoaded)
            {
                classicHud = PlayerPrefs.GetInt(ClassicHudKey, 0) == 1;
                isLoaded = true;
            }

            return classicHud;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken ayarları yeniden okutur
    {
        isLoaded = false;
    }

    public static void SetClassicHud(bool value) // eski arayüzü açıp kapatır, kaydeder ve bildirir
    {
        classicHud = value;
        isLoaded = true;
        PlayerPrefs.SetInt(ClassicHudKey, value ? 1 : 0);
        OnChanged?.Invoke();
    }
}

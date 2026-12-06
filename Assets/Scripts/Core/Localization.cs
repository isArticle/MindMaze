using System;
using UnityEngine;

public enum Language
{
    English,
    Turkish
}

public static class Localization
{
    private const string PrefsKey = "language";

    private static Language current;
    private static bool isLoaded;

    public static event Action OnLanguageChanged;

    public static Language Current // kayıtlı dili verir, ilk çağrıda kayıttan okur
    {
        get
        {
            if (!isLoaded)
            {
                current = (Language)PlayerPrefs.GetInt(PrefsKey, (int)Language.English);
                isLoaded = true;
            }

            return current;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken dili yeniden okutur
    {
        isLoaded = false;
    }

    public static void SetLanguage(Language language) // dili değiştirip kaydeder, yazıların yenilenmesi için bildirir
    {
        current = language;
        isLoaded = true;
        PlayerPrefs.SetInt(PrefsKey, (int)language);
        OnLanguageChanged?.Invoke();
    }

    public static string Get(string key) // anahtarın seçili dildeki metnini verir, bulunamazsa anahtarı döndürür
    {
        if (LocalizedTexts.Table.TryGetValue(key, out string[] pair))
        {
            return pair[(int)Current];
        }

        return key;
    }
}

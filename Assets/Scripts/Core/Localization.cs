using System.Collections.Generic;
using UnityEngine;

public static class Localization
{
    private static readonly Dictionary<string, string> Overrides = new Dictionary<string, string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken oyuna özel metinleri temizler
    {
        Overrides.Clear();
    }

    public static void Override(string key, string text) // bu oyun için bir anahtarın metnini değiştirir
    {
        Overrides[key] = text;
    }

    public static string Get(string key) // anahtarın metnini verir, bulunamazsa anahtarı döndürür
    {
        if (string.IsNullOrEmpty(key))
        {
            return string.Empty;
        }

        if (Overrides.TryGetValue(key, out string changed))
        {
            return changed;
        }

        return LocalizedTexts.Table.TryGetValue(key, out string text) ? text : key;
    }
}

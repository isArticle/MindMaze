public static class Localization
{
    public static string Get(string key) // anahtarın metnini verir, bulunamazsa anahtarı döndürür
    {
        if (string.IsNullOrEmpty(key))
        {
            return string.Empty;
        }

        return LocalizedTexts.Table.TryGetValue(key, out string text) ? text : key;
    }
}

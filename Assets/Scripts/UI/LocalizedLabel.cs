using TMPro;
using UnityEngine;

public class LocalizedLabel : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [Tooltip("LocalizedTexts tablosundaki anahtar.")]
    [SerializeField] private string key;

    private void OnEnable() // metni seçili dilde yazar, dil değişimini dinler
    {
        Localization.OnLanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        Localization.OnLanguageChanged -= Refresh;
    }

    private void Refresh() // yazıyı seçili dile göre yeniler
    {
        label.text = Localization.Get(key);
    }
}

using TMPro;
using UnityEngine;

public class LocalizedLabel : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [Tooltip("LocalizedTexts tablosundaki anahtar.")]
    [SerializeField] private string key;

    private void OnEnable() // metni tablodaki anahtardan yazar
    {
        label.text = Localization.Get(key);
    }
}

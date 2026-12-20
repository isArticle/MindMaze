using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PresentationMode : MonoBehaviour
{
    [SerializeField] private TestPage[] pages;
    [SerializeField] private GameObject helpPanel;
    [SerializeField] private TMP_Text menuLabel;
    [SerializeField] private TMP_Text statusLabel;

    private const int MaxActions = 9;

    private bool isActive;
    private int pageIndex;

    private bool HasPages => pages != null && pages.Length > 0 && pages[pageIndex] != null && menuLabel != null;

    private void Awake() // sunum modu kapalı başlar
    {
        helpPanel.SetActive(false);
    }

    private void OnEnable() // eylem sonuçlarını dinler
    {
        TestPage.OnStatus += HandleStatus;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        TestPage.OnStatus -= HandleStatus;
    }

    private void Update() // F10 menüyü açar; açıkken sol/sağ ok sayfa değiştirir, 1-9 eylemi çalıştırır
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard.f10Key.wasPressedThisFrame)
        {
            isActive = !isActive;
            helpPanel.SetActive(isActive);
            Refresh();
        }

        if (isActive && HasPages && !PauseMenu.IsPaused)
        {
            HandleKeys(keyboard);
        }
    }

    private void HandleKeys(Keyboard keyboard) // ok tuşları sayfayı, sayı tuşları sayfadaki eylemi seçer
    {
        if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
        {
            int step = keyboard.rightArrowKey.wasPressedThisFrame ? 1 : pages.Length - 1;
            pageIndex = (pageIndex + step) % pages.Length;
            Refresh();
        }

        for (int i = 0; i < pages[pageIndex].Actions.Count && i < MaxActions; i++)
        {
            if (keyboard[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame)
            {
                pages[pageIndex].Actions[i].Run();
            }
        }
    }

    private string PageHeader() // altı sayfanın adını yan yana yazar, açık olanı köşeli parantez ve kalın gösterir
    {
        StringBuilder header = new StringBuilder();

        for (int i = 0; i < pages.Length; i++)
        {
            header.Append(i == pageIndex ? "<b>[" + pages[i].Title + "]</b>  " : pages[i].Title + "  ");
        }

        return header.ToString();
    }

    private void HandleStatus(string message) // yapılan işi durum satırında gösterir
    {
        statusLabel.text = message;
    }

    private void Refresh() // sayfa adını ve numaralı eylem listesini yazar; kurulum yapılmadıysa uyarır
    {
        if (!HasPages)
        {
            statusLabel.text = "Test sayfaları yok: Tools > Setup > Sahneyi Kur ve Düzenle çalıştır";
            return;
        }

        StringBuilder text = new StringBuilder();
        text.AppendLine("TEST MODU (F10)   ←/→ sayfa değiştirir, 1-9 eylem");
        text.AppendLine(PageHeader());

        for (int i = 0; i < pages[pageIndex].Actions.Count && i < MaxActions; i++)
        {
            text.AppendLine((i + 1) + "  " + pages[pageIndex].Actions[i].Label);
        }

        menuLabel.text = text.ToString();
    }
}

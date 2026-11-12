using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractPromptUI : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Image holdCircle;

    private void Awake() // başta yazıyı ve çemberi gizler
    {
        ShowPrompt(string.Empty);
        ShowHoldProgress(0f);
    }

    private void OnEnable() // etkileşim ve hap içme event'lerine abone olur
    {
        PlayerInteractor.OnPromptChanged += ShowPrompt;
        PlayerInteractor.OnHoldProgressChanged += ShowHoldProgress;
        PillUse.OnHoldProgressChanged += ShowHoldProgress;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        PlayerInteractor.OnPromptChanged -= ShowPrompt;
        PlayerInteractor.OnHoldProgressChanged -= ShowHoldProgress;
        PillUse.OnHoldProgressChanged -= ShowHoldProgress;
    }

    private void ShowPrompt(string text) // ortadaki etkileşim yazısı buradan değişiyor
    {
        label.text = text;
        label.enabled = !string.IsNullOrEmpty(text);
    }

    private void ShowHoldProgress(float progress) // basılı tutma çemberi buradan doluyor
    {
        holdCircle.fillAmount = progress;
        holdCircle.enabled = progress > 0f;
    }
}

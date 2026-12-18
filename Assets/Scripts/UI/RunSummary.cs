using TMPro;
using UnityEngine;

public class RunSummary : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void OnEnable() // koşu bitişini dinler
    {
        RunTimer.OnRunFinished += HandleFinished;
        label.text = string.Empty;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        RunTimer.OnRunFinished -= HandleFinished;
    }

    private void HandleFinished(float time) // kazanma ekranında süreyi gösterir
    {
        label.text = RunTimer.Format(time);
    }
}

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

    private void HandleFinished(float time, float best, bool isNewBest) // kazanma ekranında süreyi ve en iyi süreyi gösterir
    {
        string record = isNewBest ? Localization.Get("menu_new_best") : Localization.Get("menu_best") + " " + RunTimer.Format(best);
        label.text = RunTimer.Format(time) + "\n" + record;
    }
}

using UnityEngine;

public class TorchSequencePuzzle : RoomPuzzle
{
    [Tooltip("Mangalların doğru yakılma sırası.")]
    [SerializeField] private PuzzleBrazier[] order;

    private int nextIndex;

    private void OnEnable() // mangallara dokunulmasını dinler
    {
        foreach (PuzzleBrazier brazier in order)
        {
            brazier.OnTouched += HandleTouched;
        }
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        foreach (PuzzleBrazier brazier in order)
        {
            brazier.OnTouched -= HandleTouched;
        }
    }

    protected override bool CheckSolved() // sıradaki mangal kalmadıysa çözülmüştür
    {
        return nextIndex >= order.Length;
    }

    protected override void ApplySolution() // tüm mangalları yakar
    {
        foreach (PuzzleBrazier brazier in order)
        {
            brazier.Ignite();
        }

        nextIndex = order.Length;
    }

    private void HandleTouched(PuzzleBrazier brazier) // sıradaki mangal yakılırsa ilerler, yanlış mangal hepsini söndürür
    {
        if (IsSolved)
        {
            return;
        }

        if (brazier == order[nextIndex])
        {
            brazier.Ignite();
            nextIndex++;
            ReportProgress(brazier.transform.position);
            Evaluate();
            return;
        }

        ExtinguishAll();
        ReportMistake(brazier.transform.position);
    }

    private void ExtinguishAll() // yanlış sıra olunca tüm mangalları söndürüp baştan başlatır
    {
        foreach (PuzzleBrazier brazier in order)
        {
            brazier.Extinguish();
        }

        nextIndex = 0;
    }
}

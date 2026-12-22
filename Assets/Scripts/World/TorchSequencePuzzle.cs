using UnityEngine;

public class TorchSequencePuzzle : RoomPuzzle
{
    [Tooltip("Mangalların doğru yakılma sırası.")]
    [SerializeField] private PuzzleBrazier[] order;

    [Tooltip("Sırayı anlatan notun anahtarı; metindeki {0}..{3} yerlerine mumların sözü yazılır.")]
    [SerializeField] private string clueKey = "note_2";

    [Tooltip("Notta kalın yazılacak kelimeler.")]
    [SerializeField] private string[] keywords = { "door", "chair", "books", "bed" };

    private int nextIndex;

    private void Awake() // her oyunda yakma sırasını karıştırır ve notu bu sıraya göre yazar
    {
        Shuffle();
        WriteClue();
    }

    private void Shuffle() // mumların sırasını rastgele yapar
    {
        for (int i = order.Length - 1; i > 0; i--)
        {
            int other = Random.Range(0, i + 1);
            (order[i], order[other]) = (order[other], order[i]);
        }
    }

    private string Embolden(string clue) // ipucundaki anahtar kelimeyi kalın yapar
    {
        foreach (string word in keywords)
        {
            clue = clue.Replace(word, "<b>" + word + "</b>");
        }

        return clue;
    }

    private void WriteClue() // notun metnindeki boşlukları yeni sıraya göre doldurur
    {
        object[] clues = new object[order.Length];

        for (int i = 0; i < order.Length; i++)
        {
            clues[i] = Embolden(order[i].Clue);
        }

        Localization.Override(clueKey, string.Format(LocalizedTexts.Table[clueKey], clues));
    }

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

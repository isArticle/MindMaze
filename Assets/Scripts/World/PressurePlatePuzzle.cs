using UnityEngine;

public class PressurePlatePuzzle : RoomPuzzle
{
    [SerializeField] private ItemPlate[] plates;

    private void OnEnable() // plakalara eşya konmasını dinler
    {
        foreach (ItemPlate plate in plates)
        {
            plate.OnPlaced += HandlePlaced;
            plate.OnRejected += HandleRejected;
        }
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        foreach (ItemPlate plate in plates)
        {
            plate.OnPlaced -= HandlePlaced;
            plate.OnRejected -= HandleRejected;
        }
    }

    protected override bool CheckSolved() // tüm plakalar doluysa çözülmüştür
    {
        foreach (ItemPlate plate in plates)
        {
            if (!plate.IsFilled)
            {
                return false;
            }
        }

        return true;
    }

    protected override void ApplySolution() // tüm plakaları doldurur
    {
        foreach (ItemPlate plate in plates)
        {
            plate.ForceFill();
        }
    }

    private void HandlePlaced(ItemPlate plate) // doğru eşya konunca ilerleme sesi çalar, tüm plakalar doluysa bulmaca çözülür
    {
        ReportProgress(plate.transform.position);
        Evaluate();
    }

    private void HandleRejected(ItemPlate plate) // yanlış eşyada hata sesi çalar
    {
        ReportMistake(plate.transform.position);
    }
}

using System;
using UnityEngine;

public class SymbolPuzzle : RoomPuzzle
{
    [SerializeField] private RotatingStone[] stones;
    [Tooltip("Her taşın olması gereken simge sırası (stones ile aynı sırada).")]
    [SerializeField] private int[] solution;

    private void OnEnable() // taşların çevrilmesini dinler
    {
        foreach (RotatingStone stone in stones)
        {
            stone.OnTurned += HandleTurned;
        }
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        foreach (RotatingStone stone in stones)
        {
            stone.OnTurned -= HandleTurned;
        }
    }

    protected override bool CheckSolved() // her taş doğru simgedeyse çözülmüştür
    {
        for (int i = 0; i < stones.Length; i++)
        {
            if (stones[i].Current != solution[i])
            {
                return false;
            }
        }

        return true;
    }

    protected override void ApplySolution() // taşları doğru simgelere getirip kilitler
    {
        for (int i = 0; i < stones.Length; i++)
        {
            stones[i].SetIndex(solution[i]);
        }

        LockStones();
    }

    private void HandleTurned(RotatingStone stone) // taş doğru simgeye gelince onay sesini bildirir, hepsi doğruysa bulmaca çözülüp taşlar kilitlenir
    {
        int index = Array.IndexOf(stones, stone);

        if (index >= 0 && stone.Current == solution[index])
        {
            ReportProgress(stone.transform.position);
        }

        Evaluate();

        if (IsSolved)
        {
            LockStones();
        }
    }

    private void LockStones() // tüm taşları kilitler
    {
        foreach (RotatingStone each in stones)
        {
            each.Lock();
        }
    }
}

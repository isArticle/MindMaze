using System.Collections.Generic;
using UnityEngine;

public class PuzzleTestPage : TestPage
{
    [SerializeField] private RoomPuzzle[] puzzles;
    [SerializeField] private NightmareRoom nightmare;

    public override string Title => "Bulmaca"; // sayfa adı

    protected override void Build(List<TestAction> list) // her bulmacayı çözme, hepsini çözme ve kâbusu başlatma eylemlerini ekler
    {
        foreach (RoomPuzzle puzzle in puzzles)
        {
            RoomPuzzle target = puzzle;
            list.Add(new TestAction("Solve " + target.name, () => Solve(target)));
        }

        list.Add(new TestAction("Solve all", SolveAll));
        list.Add(new TestAction("Start nightmare", StartNightmare));
    }

    private void Solve(RoomPuzzle puzzle) // bulmacayı çözdürür, mühür kaidede belirir
    {
        puzzle.ForceSolve();
        Report("Solved " + puzzle.name);
    }

    private void SolveAll() // tüm bulmacaları çözdürür
    {
        foreach (RoomPuzzle puzzle in puzzles)
        {
            puzzle.ForceSolve();
        }

        Report("All puzzles solved");
    }

    private void StartNightmare() // kâbus odasını mührü almadan başlatır
    {
        nightmare.Begin();
        Report("Nightmare started");
    }
}

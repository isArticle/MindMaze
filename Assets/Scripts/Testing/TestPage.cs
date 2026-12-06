using System;
using System.Collections.Generic;
using UnityEngine;

public readonly struct TestAction
{
    public readonly string Label;
    public readonly Action Run;

    public TestAction(string label, Action run) // eylemin adı ve çalıştıracağı iş
    {
        Label = label;
        Run = run;
    }
}

public abstract class TestPage : MonoBehaviour
{
    public static event Action<string> OnStatus;

    private List<TestAction> actions;

    public abstract string Title { get; }

    public IReadOnlyList<TestAction> Actions // sayfanın eylemlerini ilk istekte kurup saklar
    {
        get
        {
            if (actions == null)
            {
                actions = new List<TestAction>();
                Build(actions);
            }

            return actions;
        }
    }

    protected abstract void Build(List<TestAction> list); // sayfa kendi eylemlerini listeye ekler

    protected void Report(string message) // yapılan işi sunum yazısında göstermek için bildirir
    {
        OnStatus?.Invoke(message);
    }
}

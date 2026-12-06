using System;
using UnityEngine;

public abstract class RoomPuzzle : MonoBehaviour
{
    public static event Action<RoomPuzzle> OnSolved;
    public static event Action<Vector3> OnProgress;
    public static event Action<Vector3> OnMistake;

    [Tooltip("Çözüldüğünde sesin çalacağı yer (odanın kaidesi). Boşsa bu obje.")]
    [SerializeField] private Transform soundAnchor;

    private bool isSolved;

    public bool IsSolved => isSolved;
    public Vector3 Anchor => soundAnchor != null ? soundAnchor.position : transform.position;

    protected abstract bool CheckSolved(); // çözüm koşulunu her bulmaca kendi belirler

    protected abstract void ApplySolution(); // bulmacayı doğru çözümüne getirir (test modu)

    public void ForceSolve() // bulmacayı çözdürür ve çözüldü olarak bildirir (test modu)
    {
        ApplySolution();
        Evaluate();
    }

    protected void ReportProgress(Vector3 at) // doğru bir adım atılınca sesi çalsın diye bildirir
    {
        OnProgress?.Invoke(at);
    }

    protected void ReportMistake(Vector3 at) // yanlış hamlede sesi çalsın diye bildirir
    {
        OnMistake?.Invoke(at);
    }

    protected void Evaluate() // çözüm koşulu sağlandıysa bulmacayı bir kez çözülmüş sayıp bildirir
    {
        if (isSolved || !CheckSolved())
        {
            return;
        }

        isSolved = true;
        OnSolved?.Invoke(this);
    }
}

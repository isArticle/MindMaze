using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public abstract class MazeGate : MonoBehaviour
{
    [SerializeField] private BoxCollider blocker;
    [SerializeField] private NavMeshObstacle obstacle;
    [SerializeField] private Transform panel;
    [Tooltip("Açıkken panelin zeminin ne kadar altında duracağı.")]
    [SerializeField] private float loweredDepth = 8.1f;
    [SerializeField] private float slideDuration = 1.5f;
    [Tooltip("Geçitte biri ya da bir eşya varsa bu aralıkla tekrar bakar.")]
    [SerializeField] private float retryDelay = 0.5f;
    [SerializeField] private float clearance = 0.5f;

    private bool closed;

    public static event Action<Vector3> OnMoved;

    public bool IsClosed => closed;

    protected virtual void Awake() // geçit açık başlar, panel zeminin altındadır
    {
        panel.localPosition = Vector3.down * loweredDepth;
        SetClosed(false);
    }

    protected IEnumerator Close() // geçit boşalınca yolu kapatır ve paneli yükseltir
    {
        while (IsOccupied())
        {
            yield return new WaitForSeconds(retryDelay);
        }

        SetClosed(true);
        yield return Slide(Vector3.zero);
    }

    protected IEnumerator Open() // paneli indirip yolu açar
    {
        yield return Slide(Vector3.down * loweredDepth);
        SetClosed(false);
    }

    private void SetClosed(bool value) // collider'ı ve NavMesh engelini birlikte açıp kapatır
    {
        closed = value;
        blocker.enabled = value;
        obstacle.enabled = value;
    }

    private IEnumerator Slide(Vector3 goal) // paneli hedefe doğru süre boyunca kaydırır
    {
        OnMoved?.Invoke(transform.position);
        Vector3 start = panel.localPosition;

        for (float time = 0f; time < slideDuration; time += Time.deltaTime)
        {
            panel.localPosition = Vector3.Lerp(start, goal, time / slideDuration);
            yield return null;
        }

        panel.localPosition = goal;
    }

    private bool IsOccupied() // kapanacak yerde oyuncu, yaratık ya da yerde eşya var mı
    {
        Vector3 center = transform.TransformPoint(blocker.center);
        Vector3 half = blocker.size / 2f + Vector3.one * clearance;

        foreach (Collider hit in Physics.OverlapBox(center, half, transform.rotation, Physics.AllLayers, QueryTriggerInteraction.Collide))
        {
            if (IsObstruction(hit))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsObstruction(Collider hit) // collider kapının sıkıştırmaması gereken bir şeye mi ait
    {
        bool actor = hit.GetComponentInParent<CharacterController>() != null || hit.GetComponentInParent<Creature>() != null;
        return actor || hit.GetComponentInParent<WorldItem>() != null;
    }
}

using UnityEngine;
using UnityEngine.AI;

public class RetreatState : State
{
    private float timeInDark;

    public RetreatState(Creature creature) : base(creature) // kaçış state'ini yaratığa bağlar
    {
    }

    public override void Enter() // kaçış başlarken oyuncudan uzak bir hedef seçer
    {
        timeInDark = 0f;
        MoveAwayFromTarget();
    }

    public override void Tick() // karanlıkta yeterince kalınca tekrar kovalamaya döner
    {
        if (creature.IsInLight)
        {
            timeInDark = 0f;

            if (creature.HasReachedDestination)
            {
                MoveAwayFromTarget();
            }

            return;
        }

        timeInDark += Time.deltaTime;

        if (timeInDark >= creature.RetreatSafeTime)
        {
            creature.ChangeState(creature.ChaseState);
        }
    }

    private void MoveAwayFromTarget() // oyuncunun ters yönündeki bir noktaya yürür
    {
        Vector3 awayDirection = creature.transform.position - creature.Target.position;
        awayDirection.y = 0f;

        Vector3 desiredPoint = creature.transform.position + awayDirection.normalized * creature.RetreatDistance;

        if (NavMesh.SamplePosition(desiredPoint, out NavMeshHit hit, creature.RetreatDistance, NavMesh.AllAreas))
        {
            creature.Agent.SetDestination(hit.position);
        }
    }
}

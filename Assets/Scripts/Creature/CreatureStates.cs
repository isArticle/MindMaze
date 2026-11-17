using UnityEngine;
using UnityEngine.AI;

public abstract class State
{
    protected float timer;

    public virtual void Enter(Creature creature) // state'e girerken sayacı sıfırlar
    {
        timer = 0f;
    }

    public abstract void Tick(Creature creature); // state aktifken her karede çalışır

    protected bool RetreatIfInLight(Creature creature) // yaratık ışıktaysa kaçış state'ine geçirir
    {
        if (!creature.IsInLight)
        {
            return false;
        }

        creature.ChangeState(creature.RetreatState);
        return true;
    }
}

public class ChaseState : State
{
    public override void Tick(Creature creature) // oyuncuyu labirent yollarından kovalar; ışıktaysa ya da base kapısına dayanıp giremiyorsa geri çekilir, yakınsa saldırır
    {
        if (RetreatIfInLight(creature))
        {
            return;
        }

        if (creature.DistanceToTarget <= creature.AttackRange)
        {
            creature.ChangeState(creature.AttackState);
            return;
        }

        if (creature.IsBlockedFromTarget)
        {
            creature.ChangeState(creature.RetreatState);
            return;
        }

        creature.Agent.SetDestination(creature.Target.position);
    }
}

public class AttackState : State
{
    public override void Enter(Creature creature) // temas anında beklemeden vurur
    {
        base.Enter(creature);
        creature.TryAttack();
    }

    public override void Tick(Creature creature) // durmadan takip eder, temas sürdükçe bekleme süresi dolunca tekrar vurur; uzaklaşırsa kovalar, ışıkta kaçar
    {
        if (RetreatIfInLight(creature))
        {
            return;
        }

        if (creature.DistanceToTarget > creature.AttackRange)
        {
            creature.ChangeState(creature.ChaseState);
            return;
        }

        creature.FaceTarget();
        creature.Agent.SetDestination(creature.Target.position);
        creature.TryAttack();
    }
}

public class RetreatState : State
{
    public override void Enter(Creature creature) // kaçış başlarken oyuncudan uzak bir hedef seçer
    {
        base.Enter(creature);
        MoveAwayFromTarget(creature);
    }

    public override void Tick(Creature creature) // karanlıkta yeterince kalınca tekrar kovalamaya döner
    {
        timer = creature.IsInLight ? 0f : timer + Time.deltaTime;

        if (timer >= creature.RetreatSafeTime)
        {
            creature.ChangeState(creature.ChaseState);
        }
        else if (creature.HasReachedDestination)
        {
            MoveAwayFromTarget(creature);
        }
    }

    private void MoveAwayFromTarget(Creature creature) // oyuncunun ters yönünde, yaratığın girebildiği alanlarda bir noktaya yürür
    {
        Vector3 awayDirection = creature.transform.position - creature.Target.position;
        awayDirection.y = 0f;

        Vector3 desiredPoint = creature.transform.position + awayDirection.normalized * creature.RetreatDistance;

        if (NavMesh.SamplePosition(desiredPoint, out NavMeshHit hit, creature.RetreatDistance, creature.Agent.areaMask))
        {
            creature.Agent.SetDestination(hit.position);
        }
    }
}

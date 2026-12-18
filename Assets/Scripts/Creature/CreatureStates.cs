using UnityEngine;
using UnityEngine.AI;

public abstract class State
{
    protected float timer;

    public virtual void Enter(Creature creature) // state'e girerken sayacı sıfırlar
    {
        timer = 0f;
    }

    protected virtual bool RetreatsInLight => true; // ışıkta kaçış geçişi bu state'te geçerli mi

    protected virtual bool ChasesOnSight => false; // oyuncuyu görünce kovalama geçişi bu state'te geçerli mi

    public void Tick(Creature creature) // her karede ortak geçişleri (ışıkta kaç, görürsen kovala) sırayla dener, geçiş yoksa state'in kendi işini çalıştırır
    {
        if (RetreatsInLight && RetreatIfInLight(creature))
        {
            return;
        }

        if (ChasesOnSight && ChaseIfSeen(creature))
        {
            return;
        }

        TickState(creature);
    }

    protected abstract void TickState(Creature creature); // state'e özel her kare işi

    protected bool RetreatIfInLight(Creature creature) // yaratık dayanamadığı bir ışıktaysa kaçış state'ine geçirir
    {
        if (!creature.FleesLight)
        {
            return false;
        }

        creature.ChangeState(creature.RetreatState);
        return true;
    }

    protected bool ChaseIfSeen(Creature creature) // oyuncuyu görürse kovalamaya geçer
    {
        if (!creature.CanSeeTarget)
        {
            return false;
        }

        creature.ChangeState(creature.ChaseState);
        return true;
    }

    protected bool MoveNear(Creature creature, Vector3 center, float minRadius, float maxRadius) // merkezin etrafında, yaratığın girebildiği rastgele bir noktaya yürür
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float distance = Random.Range(minRadius, maxRadius);
        Vector3 desired = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;

        if (!NavMesh.SamplePosition(desired, out NavMeshHit hit, creature.PointSampleRange, creature.Agent.areaMask))
        {
            return false;
        }

        creature.Agent.SetDestination(hit.position);
        return true;
    }

    protected bool WaitedAtDestination(Creature creature, float waitTime) // hedefe varınca verilen süre kadar bekledi mi (bakınma/duraklama)
    {
        if (!creature.HasReachedDestination)
        {
            timer = 0f;
            return false;
        }

        timer += Time.deltaTime;
        return timer >= waitTime;
    }
}

public class PatrolState : State
{
    protected override bool ChasesOnSight => true;

    public override void Enter(Creature creature) // yavaş yürür, oyuncunun çevresinde ilk devriye noktasını seçer
    {
        base.Enter(creature);
        creature.UseSpeed(creature.PatrolSpeed);
        MoveNear(creature, creature.PatrolCenter, creature.PatrolMinRadius, creature.PatrolMaxRadius);
    }

    protected override void TickState(Creature creature) // noktaya varıp biraz durunca yeni nokta seçer
    {
        if (WaitedAtDestination(creature, creature.PatrolPause))
        {
            timer = 0f;
            MoveNear(creature, creature.PatrolCenter, creature.PatrolMinRadius, creature.PatrolMaxRadius);
        }
    }
}

public class ChaseState : State
{
    public override void Enter(Creature creature) // hızlanır, yolu hemen oyuncuya çevirir (eski yarım yol kalmasın) ve yerini aklında tutar
    {
        base.Enter(creature);
        creature.UseSpeed(creature.ChaseSpeed);
        creature.RememberPosition(creature.Target.position);
        creature.Agent.SetDestination(creature.Target.position);
    }

    protected override void TickState(Creature creature) // görürken peşinden koşar; kısa süre gözden kaybolursa yine gider, uzun kaybolursa aramaya geçer; yakınsa saldırır, base kapısında geri çekilir
    {
        if (creature.CanSeeTarget)
        {
            timer = 0f;
            creature.RememberPosition(creature.Target.position);
        }
        else
        {
            timer += Time.deltaTime;
        }

        if (timer >= creature.LoseSightTime)
        {
            creature.ChangeState(creature.SearchState);
            return;
        }

        if (creature.CanStrikeTarget)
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

public class SearchState : State
{
    protected override bool ChasesOnSight => true;

    private float searchTimer;
    private float hiddenTimer;
    private bool hasArrived;

    public override void Enter(Creature creature) // son bilinen yere gider
    {
        base.Enter(creature);
        searchTimer = 0f;
        hiddenTimer = 0f;
        hasArrived = false;
        creature.UseSpeed(creature.SearchSpeed);
        creature.Agent.SetDestination(creature.LastKnownPosition);
    }

    protected override void TickState(Creature creature) // vardığı yerde bakınıp çevresinde dolaşır, süre dolunca devriyeye döner
    {
        searchTimer += Time.deltaTime;

        if (searchTimer >= creature.SearchDuration || GivesUpOnHidden(creature))
        {
            creature.ChangeState(creature.PatrolState);
            return;
        }

        if (WaitedAtDestination(creature, creature.LookAroundTime))
        {
            timer = 0f;
            MoveNear(creature, creature.LastKnownPosition, 0f, creature.SearchRadius);
        }
    }

    private bool GivesUpOnHidden(Creature creature) // oyuncu saklanıyorsa son görülen yere vardıktan kısa süre sonra vazgeçer
    {
        hasArrived |= creature.HasReachedDestination;

        if (!hasArrived || !creature.IsTargetHidden)
        {
            return false;
        }

        hiddenTimer += Time.deltaTime;
        return hiddenTimer >= creature.HiddenSearchTime;
    }
}

public class InvestigateState : State
{
    protected override bool ChasesOnSight => true;

    public override void Enter(Creature creature) // duyduğu sesin geldiği yere gider
    {
        base.Enter(creature);
        creature.UseSpeed(creature.SearchSpeed);
        creature.Agent.SetDestination(creature.NoisePosition);
    }

    protected override void TickState(Creature creature) // sesin yerine varınca orada aramaya başlar
    {
        if (creature.HasReachedDestination)
        {
            creature.RememberPosition(creature.NoisePosition);
            creature.ChangeState(creature.SearchState);
        }
    }
}

public class AttackState : State
{
    public override void Enter(Creature creature) // temas anında beklemeden vurur
    {
        base.Enter(creature);
        creature.TryAttack();
    }

    protected override void TickState(Creature creature) // durmadan takip eder, temas sürdükçe bekleme süresi dolunca tekrar vurur; uzaklaşırsa kovalar
    {
        if (!creature.CanStrikeTarget)
        {
            creature.ChangeState(creature.ChaseState);
            return;
        }

        creature.RememberPosition(creature.Target.position);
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
        creature.UseSpeed(creature.ChaseSpeed);
        MoveAwayFromTarget(creature);
    }

    protected override bool RetreatsInLight => false;

    protected override void TickState(Creature creature) // karanlıkta yeterince kalınca devriyeye döner (oyuncuyu görürse oradan yine kovalar)
    {
        timer = creature.IsInLight ? 0f : timer + Time.deltaTime;

        if (timer >= creature.RetreatSafeTime)
        {
            creature.ChangeState(creature.PatrolState);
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

public class FindHiderState : State
{
    public override void Enter(Creature creature) // girildiğini gördüğü dolaba koşar
    {
        base.Enter(creature);
        creature.UseSpeed(creature.ChaseSpeed);
        creature.Agent.SetDestination(creature.WitnessedSpot.ExitPoint.position);
    }

    protected override void TickState(Creature creature) // dolabın önünde kısa süre durup oyuncuyu dışarı çeker; oyuncu kendisi çıkarsa kovalar, dolaba ulaşamazsa aramaya geçer
    {
        if (!creature.IsTargetHidden)
        {
            creature.ChangeState(creature.ChaseState);
            return;
        }

        if (!creature.IsAtWitnessedSpot)
        {
            if (creature.HasReachedDestination)
            {
                creature.ChangeState(creature.SearchState);
            }

            return;
        }

        timer += Time.deltaTime;

        if (timer >= creature.OpenDelay)
        {
            creature.PullTargetOut();
            creature.ChangeState(creature.ChaseState);
        }
    }
}

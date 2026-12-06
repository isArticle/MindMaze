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
    public override void Enter(Creature creature) // yavaş yürür, oyuncunun çevresinde ilk devriye noktasını seçer
    {
        base.Enter(creature);
        creature.UseSpeed(creature.PatrolSpeed);
        MoveNear(creature, creature.PatrolCenter, creature.PatrolMinRadius, creature.PatrolMaxRadius);
    }

    public override void Tick(Creature creature) // oyuncuyu görürse kovalar; noktaya varıp biraz durunca yeni nokta seçer
    {
        if (RetreatIfInLight(creature) || ChaseIfSeen(creature))
        {
            return;
        }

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

    public override void Tick(Creature creature) // görürken peşinden koşar; kısa süre gözden kaybolursa yine gider, uzun kaybolursa aramaya geçer; yakınsa saldırır, ışıkta ya da base kapısında geri çekilir
    {
        if (RetreatIfInLight(creature))
        {
            return;
        }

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

    public override void Tick(Creature creature) // görürse kovalar; vardığı yerde bakınıp çevresinde dolaşır, süre dolunca devriyeye döner
    {
        if (RetreatIfInLight(creature) || ChaseIfSeen(creature))
        {
            return;
        }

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
    public override void Enter(Creature creature) // duyduğu sesin geldiği yere gider
    {
        base.Enter(creature);
        creature.UseSpeed(creature.SearchSpeed);
        creature.Agent.SetDestination(creature.NoisePosition);
    }

    public override void Tick(Creature creature) // yolda görürse kovalar; sesin yerine varınca orada aramaya başlar
    {
        if (RetreatIfInLight(creature) || ChaseIfSeen(creature))
        {
            return;
        }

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

    public override void Tick(Creature creature) // durmadan takip eder, temas sürdükçe bekleme süresi dolunca tekrar vurur; uzaklaşırsa kovalar, ışıkta kaçar
    {
        if (RetreatIfInLight(creature))
        {
            return;
        }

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

    public override void Tick(Creature creature) // karanlıkta yeterince kalınca devriyeye döner (oyuncuyu görürse oradan yine kovalar)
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

    public override void Tick(Creature creature) // dolabın önünde kısa süre durup oyuncuyu dışarı çeker; oyuncu kendisi çıkarsa kovalar, dolaba ulaşamazsa aramaya geçer
    {
        if (RetreatIfInLight(creature))
        {
            return;
        }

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

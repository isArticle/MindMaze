using UnityEngine;

public class AttackState : State
{
    private float timer;

    public AttackState(Creature creature) : base(creature) // saldırı state'ini yaratığa bağlar
    {
    }

    public override void Enter() // saldırıya başlarken yaratığı durdurur
    {
        timer = 0f;
        creature.Agent.isStopped = true;
    }

    public override void Tick() // oyuncuya döner ve aralıklarla hasar verir; uzaklaşırsa kovalar, ışıkta kaçar
    {
        if (creature.IsInLight)
        {
            creature.ChangeState(creature.RetreatState);
            return;
        }

        if (creature.DistanceToTarget > creature.AttackRange)
        {
            creature.ChangeState(creature.ChaseState);
            return;
        }

        creature.FaceTarget();
        timer += Time.deltaTime;

        if (timer >= creature.AttackInterval)
        {
            timer = 0f;
            creature.TargetDamageable.TakeDamage(creature.AttackDamage);
        }
    }

    public override void Exit() // saldırıdan çıkarken yaratığı tekrar yürütür
    {
        creature.Agent.isStopped = false;
    }
}

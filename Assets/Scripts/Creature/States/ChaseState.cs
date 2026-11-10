public class ChaseState : State
{
    public ChaseState(Creature creature) : base(creature) // kovalama state'ini yaratığa bağlar
    {
    }

    public override void Tick() // oyuncuyu kovalar; ışıktaysa kaçar, yakınsa saldırır
    {
        if (creature.IsInLight)
        {
            creature.ChangeState(creature.RetreatState);
            return;
        }

        if (creature.DistanceToTarget <= creature.AttackRange)
        {
            creature.ChangeState(creature.AttackState);
            return;
        }

        creature.Agent.SetDestination(creature.Target.position);
    }
}

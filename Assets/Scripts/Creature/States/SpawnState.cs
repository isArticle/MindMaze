using UnityEngine;

public class SpawnState : State
{
    private float timer;

    public SpawnState(Creature creature) : base(creature) // doğuş state'ini yaratığa bağlar
    {
    }

    public override void Enter() // doğuşta yaratığı yerinde tutar
    {
        timer = 0f;
        creature.Agent.isStopped = true;
    }

    public override void Tick() // bekleme süresi dolunca kovalamaya geçer
    {
        timer += Time.deltaTime;

        if (timer >= creature.SpawnDuration)
        {
            creature.ChangeState(creature.ChaseState);
        }
    }

    public override void Exit() // doğuş bitince yaratığı yürümeye açar
    {
        creature.Agent.isStopped = false;
    }
}

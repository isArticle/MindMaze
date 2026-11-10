public abstract class State
{
    protected readonly Creature creature;

    protected State(Creature creature) // state'i sahibi olan yaratığa bağlar
    {
        this.creature = creature;
    }

    public virtual void Enter() // state'e girerken bir kez çalışır
    {
    }

    public abstract void Tick(); // state aktifken her karede çalışır

    public virtual void Exit() // state'ten çıkarken bir kez çalışır
    {
    }
}

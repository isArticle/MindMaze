using UnityEngine;

public class Torch : LightSource
{
    [SerializeField] private float maxFuelSeconds = 90f;

    private float fuel;

    public override bool RestoresSanity => false;

    protected override void Awake() // yakıtı doldurur
    {
        base.Awake();
        fuel = maxFuelSeconds;
    }

    protected override void Update() // yanarken yakıtı azaltır
    {
        if (IsLit)
        {
            fuel = Mathf.Max(0f, fuel - Time.deltaTime);
        }

        base.Update();
    }

    protected override bool ShouldBeLit() // yakıt varsa yanar
    {
        return fuel > 0f;
    }
}

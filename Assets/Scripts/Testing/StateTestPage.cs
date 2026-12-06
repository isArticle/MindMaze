using System.Collections.Generic;
using UnityEngine;

public class StateTestPage : TestPage
{
    [SerializeField] private Health health;
    [SerializeField] private SanitySystem sanity;
    [SerializeField] private CreatureSpawner spawner;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float[] sanityPresets = { 100f, 80f, 55f, 30f, 10f };
    [SerializeField] private float damage = 35f;
    [SerializeField] private float hunterDistance = 10f;

    private bool isInvincible;

    public override string Title => "Durum"; // sayfa adı

    protected override void Build(List<TestAction> list) // akıl sağlığı, can, ölümsüzlük ve yaratık eylemlerini ekler
    {
        foreach (float preset in sanityPresets)
        {
            float value = preset;
            list.Add(new TestAction("Sanity " + value, () => SetSanity(value)));
        }

        list.Add(new TestAction("Damage " + damage, TakeDamage));
        list.Add(new TestAction("Invincible on/off", ToggleInvincible));
        list.Add(new TestAction("Hunter ahead", SpawnHunter));
        list.Add(new TestAction("Clear creatures", ClearCreatures));
    }

    private void SetSanity(float value) // akıl sağlığını ayarlar
    {
        sanity.SetCurrent(value);
        Report("Sanity " + value);
    }

    private void TakeDamage() // oyuncuya hasar verir
    {
        health.TakeDamage(damage);
        Report("Damage " + damage);
    }

    private void ToggleInvincible() // ölümsüzlüğü açıp kapatır
    {
        isInvincible = !isInvincible;
        health.SetInvincible(isInvincible);
        Report("Invincible " + isInvincible);
    }

    private void SpawnHunter() // önünde onu kovalayan bir yaratık doğurur
    {
        Creature creature = spawner.SpawnSiege(cameraTransform.position + cameraTransform.forward * hunterDistance);

        if (creature != null)
        {
            creature.Hunt();
        }

        Report(creature != null ? "Hunter spawned" : "No NavMesh ahead");
    }

    private void ClearCreatures() // tüm yaratıkları siler
    {
        spawner.ClearCreatures();
        Report("Creatures cleared");
    }
}

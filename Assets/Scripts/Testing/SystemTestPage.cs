using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SystemTestPage : TestPage
{
    [SerializeField] private Health health;
    [SerializeField] private Stamina stamina;

    public override string Title => "Sistem"; // sayfa adı

    protected override void Build(List<TestAction> list) // iyileşme, ölüm, sahne, dil, arayüz ve süre sıfırlama eylemlerini ekler
    {
        list.Add(new TestAction("Heal + stamina", HealAll));
        list.Add(new TestAction("Kill player (respawn)", Kill));
        list.Add(new TestAction("Reload scene", Reload));
        list.Add(new TestAction("Language EN/TR", ToggleLanguage));
        list.Add(new TestAction("Classic HUD on/off", ToggleClassicHud));
        list.Add(new TestAction("Reset best time", ResetBestTime));
    }

    private void HealAll() // canı ve enerjiyi doldurur
    {
        health.Heal(1000f);
        stamina.Refill();
        Report("Healed");
    }

    private void Kill() // ölümsüzlüğü kapatıp oyuncuyu öldürür (yeniden doğmayı test etmek için)
    {
        health.SetInvincible(false);
        health.TakeDamage(1000f);
    }

    private void Reload() // sahneyi baştan yükler (bulmacalar ve yuvalar sıfırlanır)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ToggleLanguage() // dili değiştirir
    {
        Localization.SetLanguage(Localization.Current == Language.English ? Language.Turkish : Language.English);
        Report("Language " + Localization.Current);
    }

    private void ToggleClassicHud() // eski arayüzü açıp kapatır
    {
        GameSettings.SetClassicHud(!GameSettings.ClassicHud);
        Report("Classic HUD " + GameSettings.ClassicHud);
    }

    private void ResetBestTime() // kayıtlı en iyi süreyi siler
    {
        RunTimer.ResetBest();
        Report("Best time reset");
    }
}

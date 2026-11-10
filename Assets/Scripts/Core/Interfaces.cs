using UnityEngine;

public interface ILightSource
{
    bool IsLit { get; }
    float Radius { get; }
    Vector3 Position { get; }
}

public interface IDamageable
{
    void TakeDamage(float amount); // hasar alabilen her şey bunu uygular
}

public interface IInteractable
{
    string GetPrompt(PlayerInteractor interactor); // bakınca ekranda çıkacak yazı
    bool RequiresHold(PlayerInteractor interactor); // E'yi basılı tutmak gerekiyor mu
    void Interact(PlayerInteractor interactor); // E ile etkileşim olunca çalışır
}

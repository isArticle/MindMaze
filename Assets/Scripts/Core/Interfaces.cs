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
    string GetPrompt(Hands hands); // bakınca ekranda çıkacak yazı
    bool RequiresHold(Hand hand, Hands hands); // o elin tuşunu basılı tutmak gerekiyor mu
    void Interact(Hand hand, Hands hands); // E (sağ el) veya Q (sol el) ile etkileşim olunca çalışır
}

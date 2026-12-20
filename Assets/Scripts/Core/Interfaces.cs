using UnityEngine;

public interface ILightSource
{
    bool IsLit { get; }
    float Radius { get; }
    Vector3 Position { get; }
    bool RestoresSanity { get; }
    bool Contains(Vector3 point); // nokta bu ışığın etkisinde mi
}

public interface IDamageable
{
    void TakeDamage(float amount); // hasar alabilen her şey bunu uygular
}

public interface IHeldItem
{
    void Bind(Hands owner, Hand heldIn); // elde modeli oluşunca hangi elde ve kimde tutulduğunu öğrenir
}

public interface IInteractable
{
    string GetPrompt(Hands hands); // bakınca ekranda çıkacak yazı
    bool RequiresHold(Hand hand, Hands hands); // o elin tuşunu basılı tutmak gerekiyor mu
    void Interact(Hand hand, Hands hands); // E (sağ el) veya Q (sol el) ile etkileşim olunca çalışır
}

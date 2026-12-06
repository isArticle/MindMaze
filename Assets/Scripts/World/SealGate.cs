using UnityEngine;

public class SealGate : MazeGate
{
    [Tooltip("Mühür bu mesafe içinde yerden alınırsa geçit kalıcı olarak kapanır.")]
    [SerializeField] private float listenRadius = 50f;

    private bool triggered;

    private void OnEnable() // eşya alma event'ine abone olur
    {
        WorldItem.OnPickedUp += HandlePickedUp;
    }

    private void OnDisable() // aboneliği bırakır
    {
        WorldItem.OnPickedUp -= HandlePickedUp;
    }

    private void HandlePickedUp(ItemData item, Vector3 position) // yakında bir mühür alınınca geçidi bir kez kapatır
    {
        if (triggered || !(item is SealData))
        {
            return;
        }

        if (Vector3.Distance(position, transform.position) > listenRadius)
        {
            return;
        }

        triggered = true;
        StartCoroutine(Close());
    }
}

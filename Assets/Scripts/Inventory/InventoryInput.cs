using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryInput : MonoBehaviour
{
    [SerializeField] private Inventory inventory;

    private void Update() // her karede envanter girdilerini okur
    {
        ReadScroll();
        ReadNumberKeys();
    }

    private void ReadScroll() // fare tekerleğiyle slot kaydırır
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll < 0f)
        {
            inventory.SelectRelative(1);
        }
        else if (scroll > 0f)
        {
            inventory.SelectRelative(-1);
        }
    }

    private void ReadNumberKeys() // 1-8 tuşlarıyla slot seçer
    {
        for (int i = 0; i < inventory.SlotCount; i++)
        {
            Key key = Key.Digit1 + i;

            if (Keyboard.current[key].wasPressedThisFrame)
            {
                inventory.Select(i);
            }
        }
    }
}

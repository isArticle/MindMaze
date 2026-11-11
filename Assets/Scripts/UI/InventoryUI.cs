using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;

    private HotbarSlotUI[] slots;

    private void Awake() // child slotları bulur
    {
        slots = GetComponentsInChildren<HotbarSlotUI>();
    }

    private void OnEnable() // envanter event'lerine abone olur
    {
        inventory.OnSlotsChanged += HandleSlotsChanged;
        inventory.OnSelectedChanged += HandleSelectedChanged;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        inventory.OnSlotsChanged -= HandleSlotsChanged;
        inventory.OnSelectedChanged -= HandleSelectedChanged;
    }

    private void HandleSlotsChanged() // tüm slot ikonlarını günceller
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].SetItem(inventory.GetItem(i));
        }
    }

    private void HandleSelectedChanged(int selectedIndex) // seçili slotun çerçevesini gösterir
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].SetSelected(i == selectedIndex);
        }
    }
}

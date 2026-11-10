using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int slotCount = 8;

    private ItemData[] slots;
    private int selectedIndex;

    public event Action OnSlotsChanged;
    public event Action<int> OnSelectedChanged;

    public int SlotCount => slotCount;
    public int SelectedIndex => selectedIndex;
    public bool HasEmptySlot => Array.IndexOf(slots, null) >= 0;

    private void Awake() // slot dizisini oluşturur
    {
        slots = new ItemData[slotCount];
    }

    private void Start() // başlangıç durumunu UI'a bildirir
    {
        OnSlotsChanged?.Invoke();
        OnSelectedChanged?.Invoke(selectedIndex);
    }

    public ItemData GetItem(int index) // istenen slottaki eşyayı verir
    {
        return slots[index];
    }

    public bool TryAdd(ItemData item) // eşyayı seçili slota, doluysa ilk boş slota koyar
    {
        int targetIndex = slots[selectedIndex] == null ? selectedIndex : Array.IndexOf(slots, null);

        if (targetIndex < 0)
        {
            return false;
        }

        slots[targetIndex] = item;
        OnSlotsChanged?.Invoke();
        return true;
    }

    public ItemData ReplaceSelected(ItemData item) // seçili slottaki eşyayı değiştirir, eskisini döndürür
    {
        ItemData previous = slots[selectedIndex];
        slots[selectedIndex] = item;
        OnSlotsChanged?.Invoke();
        return previous;
    }

    public void Select(int index) // seçili slotu değiştirir
    {
        if (index == selectedIndex || index < 0 || index >= slotCount)
        {
            return;
        }

        selectedIndex = index;
        OnSelectedChanged?.Invoke(selectedIndex);
    }

    public void SelectRelative(int step) // seçimi ileri/geri kaydırır, sonda başa döner
    {
        int next = (selectedIndex + step + slotCount) % slotCount;
        Select(next);
    }
}

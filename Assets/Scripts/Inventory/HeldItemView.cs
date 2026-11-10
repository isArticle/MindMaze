using UnityEngine;

public class HeldItemView : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform handAnchor;

    private ItemData[] shownItems;
    private GameObject[] models;

    private void Awake() // slot başına model dizilerini hazırlar
    {
        shownItems = new ItemData[inventory.SlotCount];
        models = new GameObject[inventory.SlotCount];
    }

    private void OnEnable() // envanter event'lerine abone olur
    {
        inventory.OnSlotsChanged += Refresh;
        inventory.OnSelectedChanged += HandleSelectedChanged;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        inventory.OnSlotsChanged -= Refresh;
        inventory.OnSelectedChanged -= HandleSelectedChanged;
    }

    private void HandleSelectedChanged(int index) // seçim değişince eldeki modeli yeniler
    {
        Refresh();
    }

    private void Refresh() // eldeki eşya görüntüsü buradan değişiyor
    {
        for (int i = 0; i < models.Length; i++)
        {
            UpdateSlotModel(i);

            if (models[i] != null)
            {
                models[i].SetActive(i == inventory.SelectedIndex);
            }
        }
    }

    private void UpdateSlotModel(int index) // slottaki eşya değiştiyse modelini yeniler
    {
        ItemData item = inventory.GetItem(index);

        if (item == shownItems[index])
        {
            return;
        }

        if (models[index] != null)
        {
            Destroy(models[index]);
        }

        shownItems[index] = item;
        models[index] = CreateModel(item);
    }

    private GameObject CreateModel(ItemData item) // eşyanın elde görünen modelini oluşturur
    {
        if (item == null || item.HeldPrefab == null)
        {
            return null;
        }

        return Instantiate(item.HeldPrefab, handAnchor);
    }
}

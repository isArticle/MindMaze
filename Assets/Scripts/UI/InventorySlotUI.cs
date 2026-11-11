using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image selectionFrame;

    public void SetItem(ItemData item) // slottaki ikon buradan değişiyor
    {
        bool hasItem = item != null;

        icon.enabled = hasItem;
        icon.sprite = hasItem ? item.Icon : null;
    }

    public void SetSelected(bool selected) // seçim çerçevesi buradan açılıp kapanıyor
    {
        selectionFrame.enabled = selected;
    }
}

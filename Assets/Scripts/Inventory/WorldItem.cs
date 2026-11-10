using UnityEngine;

public class WorldItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [Tooltip("{0} yerine eşyanın adı yazılır.")]
    [SerializeField] private string pickupPrompt = "E - {0} al";
    [SerializeField] private string swapPrompt = "Değiştirmek için E'yi basılı tut";

    public string GetPrompt(PlayerInteractor interactor) // ekrandaki "al" veya "değiştir" yazısını belirler
    {
        if (RequiresHold(interactor))
        {
            return swapPrompt;
        }

        return string.Format(pickupPrompt, item.DisplayName);
    }

    public bool RequiresHold(PlayerInteractor interactor) // envanter doluysa basılı tutma ister
    {
        return !interactor.Inventory.HasEmptySlot;
    }

    public void Interact(PlayerInteractor interactor) // eşyayı envantere alır veya seçili eşyayla değiştirir
    {
        Inventory inventory = interactor.Inventory;

        if (!inventory.TryAdd(item))
        {
            ItemData dropped = inventory.ReplaceSelected(item);
            DropInWorld(dropped);
        }

        Destroy(gameObject);
    }

    private void DropInWorld(ItemData dropped) // değiştirilen eşyayı yere bırakır
    {
        if (dropped == null || dropped.WorldPrefab == null)
        {
            return;
        }

        Instantiate(dropped.WorldPrefab, transform.position, transform.rotation);
    }
}

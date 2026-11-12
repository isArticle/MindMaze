using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [SerializeField] private GameObject heldPrefab;
    [SerializeField] private WorldItem worldPrefab;
    [Tooltip("0 ise eşyanın dayanıklılığı yoktur. Meşale için 100.")]
    [SerializeField] private float maxDurability;

    public string Id => id;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public GameObject HeldPrefab => heldPrefab;
    public WorldItem WorldPrefab => worldPrefab;
    public float MaxDurability => maxDurability;
}

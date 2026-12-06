using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum Hand
{
    Left,
    Right
}

public class Hands : MonoBehaviour
{
    [SerializeField] private InputActionReference dropAction;
    [Tooltip("Sadece konumu kullanılır; eşyanın duruşu kendi world prefab'ından gelir.")]
    [SerializeField] private Transform dropPoint;
    [Tooltip("İki eşya bırakılınca birbirinin içine düşmesin diye aralarındaki mesafe.")]
    [SerializeField] private float dropSpacing = 0.4f;
    [Tooltip("Eşya duvarın ya da parmaklığın içine düşmesin diye bırakma yolu bu kalınlıkta kontrol edilir.")]
    [SerializeField] private float dropCheckRadius = 0.2f;

    private readonly ItemData[] items = new ItemData[2];
    private readonly float[] durabilities = new float[2];
    private bool canDrop = true;
    private bool isGameOver;

    public event Action<Hand, ItemData> OnHandChanged;
    public event Action<Hand, float, float> OnDurabilityChanged;
    public event Action OnItemDropped;

    public static string KeyLabel(bool right, bool left) // E/Q tuş yazısını verir, iki el de uymuyorsa null
    {
        if (right && left)
        {
            return "E / Q";
        }

        if (right)
        {
            return "E";
        }

        return left ? "Q" : null;
    }

    private void OnEnable() // G tuşunu açar, saklanmayı dinler
    {
        dropAction.action.Enable();
        PlayerHiding.OnHidingChanged += HandleHidingChanged;
        GameManager.OnGameOver += HandleGameOver;
    }

    private void OnDisable() // G tuşunu kapatır, aboneliği bırakır
    {
        dropAction.action.Disable();
        PlayerHiding.OnHidingChanged -= HandleHidingChanged;
        GameManager.OnGameOver -= HandleGameOver;
    }

    private void Update() // G'ye basılınca iki eldekini de bırakır
    {
        if (canDrop && !isGameOver && dropAction.action.WasPressedThisFrame())
        {
            DropAll();
        }
    }

    private void HandleGameOver(bool won) // oyun bitince eşya bırakılamaz
    {
        isGameOver = true;
    }

    private void HandleHidingChanged(HidingSpot spot) // dolabın içindeyken eşya bırakılamaz
    {
        canDrop = spot == null;
    }

    public ItemData Get(Hand hand) // eldeki eşyayı verir
    {
        return items[(int)hand];
    }

    public bool IsEmpty(Hand hand) // el boş mu
    {
        return Get(hand) == null;
    }

    public float GetDurability(Hand hand) // eldeki eşyanın dayanıklılığını verir
    {
        return durabilities[(int)hand];
    }

    public bool TryPut(Hand hand, ItemData item, float durability) // el boşsa eşyayı dayanıklılığıyla o ele koyar
    {
        if (!IsEmpty(hand))
        {
            return false;
        }

        Set(hand, item, durability);
        return true;
    }

    public void Clear(Hand hand) // eldeki eşyayı yok eder (mühür takma, hap içme)
    {
        Set(hand, null, 0f);
    }

    public void Swap(Hand hand, ItemData item, float durability, Vector3 dropPosition) // eldeki eşyayı verilen noktaya bırakır, yeni eşyayı o ele koyar
    {
        SpawnWorldItem(Get(hand), GetDurability(hand), dropPosition);
        Set(hand, item, durability);
    }

    public void SetDurability(Hand hand, float value) // dayanıklılığı sınırlar içinde değiştirip bildirir
    {
        ItemData item = Get(hand);

        if (item == null)
        {
            return;
        }

        durabilities[(int)hand] = Mathf.Clamp(value, 0f, item.MaxDurability);
        OnDurabilityChanged?.Invoke(hand, durabilities[(int)hand], item.MaxDurability);
    }

    private void Set(Hand hand, ItemData item, float durability) // eli değiştirip bildirir
    {
        items[(int)hand] = item;
        durabilities[(int)hand] = durability;
        OnHandChanged?.Invoke(hand, item);

        float max = item != null ? item.MaxDurability : 0f;
        OnDurabilityChanged?.Invoke(hand, durability, max);
    }

    private void DropAll() // iki eldeki eşyayı önüne yere bırakır
    {
        Drop(Hand.Left, -dropSpacing);
        Drop(Hand.Right, dropSpacing);
    }

    private void Drop(Hand hand, float sideOffset) // tek eldeki eşyayı dayanıklılığıyla birlikte önüne bırakır
    {
        ItemData item = Get(hand);

        if (item == null)
        {
            return;
        }

        Vector3 position = dropPoint.position + transform.right * sideOffset;
        SpawnWorldItem(item, GetDurability(hand), ReachablePoint(position));
        Clear(hand);
    }

    private Vector3 ReachablePoint(Vector3 wanted) // bırakılacak noktayla oyuncu arasında engel varsa eşyayı engelin bu tarafında bırakır
    {
        Vector3 offset = wanted - transform.position;
        offset.y = 0f;
        Vector3 direction = offset.normalized;

        if (!Physics.SphereCast(transform.position, dropCheckRadius, direction, out RaycastHit hit, offset.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return wanted;
        }

        Vector3 point = transform.position + direction * hit.distance;
        point.y = wanted.y;
        return point;
    }

    private void SpawnWorldItem(ItemData item, float durability, Vector3 position) // eşyanın yerdeki modelini oyuncunun yönüne çevirip dayanıklılığıyla oluşturur
    {
        Quaternion rotation = transform.rotation * item.WorldPrefab.transform.rotation;
        WorldItem dropped = Instantiate(item.WorldPrefab, position, rotation);
        dropped.SetDurability(durability);
        dropped.Settle();
        OnItemDropped?.Invoke();
    }
}

using UnityEngine;

public class SealPedestal : MonoBehaviour
{
    [Tooltip("Çözülünce mührü ortaya çıkaran bulmaca. Boşsa mühür baştan görünür.")]
    [SerializeField] private RoomPuzzle puzzle;
    [SerializeField] private GameObject sealObject;
    [SerializeField] private SealData sealData;
    [Tooltip("Pusulanın mühür kapalıyken de odayı göstermesi için kaidedeki işaretçi.")]
    [SerializeField] private CompassTarget compassMarker;
    [SerializeField] private float pickupRadius = 1f;

    private void Awake() // bulmaca varsa mühür çözülene kadar gizli başlar
    {
        if (puzzle != null)
        {
            sealObject.SetActive(false);
        }
    }

    private void OnEnable() // bulmaca çözülme ve eşya alma event'lerine abone olur
    {
        RoomPuzzle.OnSolved += HandleSolved;
        WorldItem.OnPickedUp += HandlePickedUp;
    }

    private void OnDisable() // event aboneliklerini bırakır
    {
        RoomPuzzle.OnSolved -= HandleSolved;
        WorldItem.OnPickedUp -= HandlePickedUp;
    }

    private void HandleSolved(RoomPuzzle solved) // kendi bulmacası çözülünce mührü ortaya çıkarır
    {
        if (solved == puzzle)
        {
            sealObject.SetActive(true);
        }
    }

    private void HandlePickedUp(ItemData item, Vector3 at) // mühür buradan alınınca pusula işaretçisini kapatır
    {
        bool isOurSeal = item == sealData && (at - sealObject.transform.position).sqrMagnitude < pickupRadius * pickupRadius;

        if (isOurSeal && compassMarker != null)
        {
            compassMarker.enabled = false;
        }
    }
}

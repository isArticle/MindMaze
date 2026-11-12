using UnityEngine;

[CreateAssetMenu(fileName = "NewSeal", menuName = "Game/Seal Data")]
public class SealData : ItemData
{
    [Tooltip("Yuvada ve mührün üstünde görünecek işaret (isteğe bağlı).")]
    [SerializeField] private Sprite logo;

    public Sprite Logo => logo;
}

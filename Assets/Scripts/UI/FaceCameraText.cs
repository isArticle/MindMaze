using TMPro;
using UnityEngine;

public class FaceCameraText : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [Tooltip("Yazının ucu ile duvar arasında kalacak boşluk.")]
    [SerializeField] private float wallGap = 0.1f;

    private Transform cameraTransform;
    private Vector3 restPosition;
    private float halfWidth;

    private void Awake() // duruş konumunu kaydeder, kamerayı alır
    {
        restPosition = transform.position;

        if (text == null)
        {
            text = GetComponent<TMP_Text>();
        }

        CacheCamera();
    }

    private void Start() // yazının yarım genişliğini metin belli olduktan sonra ölçer
    {
        halfWidth = text.preferredWidth * transform.lossyScale.x * 0.5f;
    }

    private void LateUpdate() // yazıyı dikey eksende tam tur dönerek kameraya çevirir, duvara girecekse duvardan uzaklaştırır
    {
        if (cameraTransform == null)
        {
            CacheCamera();
            return;
        }

        Vector3 toText = restPosition - cameraTransform.position;
        toText.y = 0f;

        if (toText.sqrMagnitude < 0.0001f)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(toText, Vector3.up);
        transform.position = restPosition + Push(transform.right) + Push(-transform.right);
    }

    private Vector3 Push(Vector3 direction) // bu yandaki uç duvara değiyorsa yazının kaydırılacağı miktarı verir
    {
        float reach = halfWidth + wallGap;

        if (!Physics.Raycast(restPosition, direction, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Ignore))
        {
            return Vector3.zero;
        }

        return -direction * (reach - hit.distance);
    }

    private void CacheCamera() // ana kamerayı bulur, yoksa boş bırakır
    {
        Camera main = Camera.main;
        cameraTransform = main != null ? main.transform : null;
    }
}

using TMPro;
using UnityEngine;

public class FaceCameraText : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float maxAngle = 35f;

    private Transform cameraTransform;
    private Quaternion restRotation;
    private Vector3 restPosition;
    private Vector3 outward;
    private float halfWidth;

    private void Awake() // duruş açısını, konumunu ve yarım genişliğini kaydeder, kamerayı alır
    {
        restRotation = transform.rotation;
        restPosition = transform.position;
        outward = -transform.forward;
        halfWidth = MeasureHalfWidth();
        CacheCamera();
    }

    private void LateUpdate() // yazıyı sadece dikey eksen etrafında (sağa-sola) kameraya döndürür, duruş açısından maxAngle'dan fazla sapmasına izin vermez, sapınca öne çıkarıp duvara girmesini önler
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

        Quaternion facing = Quaternion.LookRotation(toText, Vector3.up);
        Quaternion limited = Quaternion.RotateTowards(restRotation, facing, maxAngle);
        float swing = Mathf.Sin(Quaternion.Angle(restRotation, limited) * Mathf.Deg2Rad);

        transform.rotation = limited;
        transform.position = restPosition + outward * (halfWidth * swing);
    }

    private float MeasureHalfWidth() // yazının dünya ölçüsündeki yarım genişliğini verir
    {
        if (text == null)
        {
            text = GetComponent<TMP_Text>();
        }

        return text != null ? text.preferredWidth * transform.lossyScale.x * 0.5f : 0f;
    }

    private void CacheCamera() // ana kamerayı bulur, yoksa boş bırakır
    {
        Camera main = Camera.main;
        cameraTransform = main != null ? main.transform : null;
    }
}

using UnityEngine;

public class FaceCameraText : MonoBehaviour
{
    private Transform cameraTransform;

    private void Awake() // oyuncu kamerasını bir kez alır
    {
        CacheCamera();
    }

    private void LateUpdate() // yazıyı her karede kameraya tam yüzü dönük tutar (yukarı-aşağı bakış dahil)
    {
        if (cameraTransform == null)
        {
            CacheCamera();
            return;
        }

        transform.rotation = Quaternion.LookRotation(transform.position - cameraTransform.position, cameraTransform.up);
    }

    private void CacheCamera() // ana kamerayı bulur, yoksa boş bırakır
    {
        Camera main = Camera.main;
        cameraTransform = main != null ? main.transform : null;
    }
}

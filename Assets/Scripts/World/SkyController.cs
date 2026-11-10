using UnityEngine;

public class SkyController : MonoBehaviour
{
    [SerializeField] private Light sun;
    [SerializeField] private Light moon;
    [SerializeField] private float moonMaxIntensity = 0.1f;
    [Tooltip("Ay ufuktan bu yüksekliğe (0-1) çıkınca ışığı tam şiddete ulaşır.")]
    [SerializeField] private float moonFullHeight = 0.3f;

    private static readonly int SunDirId = Shader.PropertyToID("_SunDir");
    private static readonly int MoonDirId = Shader.PropertyToID("_MoonDir");

    private void LateUpdate() // güneş ve ay yönünü gökyüzü shader'ına gönderir
    {
        Vector3 sunDirection = -sun.transform.forward;
        Vector3 moonDirection = -sunDirection;

        UpdateMoonLight(moonDirection);

        Shader.SetGlobalVector(SunDirId, sunDirection);
        Shader.SetGlobalVector(MoonDirId, moonDirection);
    }

    private void UpdateMoonLight(Vector3 moonDirection) // ay ışığının yönü ve şiddeti buradan değişiyor
    {
        moon.transform.rotation = Quaternion.LookRotation(-moonDirection);

        float height = Mathf.Clamp01(moonDirection.y / moonFullHeight);
        moon.intensity = moonMaxIntensity * height;
    }
}

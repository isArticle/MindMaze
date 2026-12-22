using System.Collections;
using UnityEngine;

public class HallucinationSounds : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float startSanity = 70f;
    [SerializeField] private float minDistance = 3f;
    [SerializeField] private float maxDistance = 8f;
    [Tooltip("Sahte sesin geldiği yön, oyuncunun önüne göre bu açı aralığında seçilir (derece).")]
    [SerializeField] private float minAngle = 100f;
    [SerializeField] private float maxAngle = 260f;
    [Tooltip("Aralık her seferinde bu çarpan aralığında rastgele değişir.")]
    [SerializeField] private float minIntervalScale = 0.7f;
    [SerializeField] private float maxIntervalScale = 1.3f;

    [Header("Aralık (sn): akıl sağlığı eşikteyken → sıfıra yakınken")]
    [SerializeField] private float calmInterval = 18f;
    [SerializeField] private float panicInterval = 6f;

    [Header("Fısıltı (3D, oyuncunun arkasında/yanında)")]
    [SerializeField] private SoundGroup whispers = new SoundGroup(1f, 0.1f);

    private float intensity;

    private void OnEnable() // akıl sağlığı event'ine abone olur, fısıltı döngüsünü başlatır
    {
        SanitySystem.OnSanityChanged += HandleSanityChanged;
        PhantomCreature.OnAmbushStarted += HandleAmbushStarted;
        StartCoroutine(HallucinationRoutine());
    }

    private void OnDisable() // event aboneliğini bırakır
    {
        SanitySystem.OnSanityChanged -= HandleSanityChanged;
        PhantomCreature.OnAmbushStarted -= HandleAmbushStarted;
    }

    private void HandleAmbushStarted(Vector3 position) // jumpscare hayaleti belirirken fısıltısı onun olduğu yerden 3D gelir (arkadaysa dönme ipucu olur)
    {
        whispers.PlayAt(position);
    }

    private void HandleSanityChanged(float current, float max) // akıl sağlığı eşiğin altına indikçe halüsinasyon şiddeti artar
    {
        intensity = 1f - Mathf.Clamp01(current / startSanity);
    }

    private IEnumerator HallucinationRoutine() // akıl sağlığı düştükçe daha sık fısıltı çalar
    {
        while (true)
        {
            float interval = Mathf.Lerp(calmInterval, panicInterval, intensity);
            yield return new WaitForSeconds(interval * Random.Range(minIntervalScale, maxIntervalScale));

            if (intensity > 0f)
            {
                whispers.PlayAt(PointBehindPlayer());
            }
        }
    }

    private Vector3 PointBehindPlayer() // oyuncunun arkasında ya da yanında, görmediği bir noktayı verir
    {
        float angle = Random.Range(minAngle, maxAngle);
        Vector3 direction = Quaternion.Euler(0f, angle, 0f) * player.forward;
        float distance = Random.Range(minDistance, maxDistance);
        return player.position + direction * distance;
    }
}

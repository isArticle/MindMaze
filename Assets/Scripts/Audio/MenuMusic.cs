using UnityEngine;

public class MenuMusic : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private float musicVolume = 0.3f;
    [Tooltip("1'den küçükse parça daha pes ve yumuşak çalar.")]
    [SerializeField] private float pitch = 0.92f;
    [Tooltip("Parçanın başında ve sonunda yumuşama süresi.")]
    [SerializeField] private float loopFadeSeconds = 3f;
    [Tooltip("Sahne değişirken sesin kısılma süresi.")]
    [SerializeField] private float leaveSeconds = 0.6f;

    private void OnEnable() // müziği sessizden başlatır
    {
        source.volume = 0f;
        source.loop = true;
        source.pitch = pitch;
        source.Play();
    }

    private void Update() // parçanın uçlarında ve sahne değişirken sesi yumuşakça kısıp açar
    {
        if (source.clip == null)
        {
            return;
        }

        float edge = Mathf.Clamp01(Mathf.Min(source.time, source.clip.length - source.time) / loopFadeSeconds);
        float goal = SceneFader.IsLoading ? 0f : musicVolume * edge;
        source.volume = Mathf.MoveTowards(source.volume, goal, musicVolume / leaveSeconds * Time.unscaledDeltaTime);
    }
}

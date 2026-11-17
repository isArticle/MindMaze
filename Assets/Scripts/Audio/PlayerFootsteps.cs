using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private HeadBob headBob;
    [SerializeField] private AudioSource source;
    [SerializeField] private SoundGroup steps = new SoundGroup(1f, 0.1f);

    private void OnEnable() // kafa sallanmasının adım event'ine abone olur
    {
        headBob.OnStep += HandleStep;
    }

    private void OnDisable() // event aboneliğini bırakır
    {
        headBob.OnStep -= HandleStep;
    }

    private void HandleStep() // ayak yere bastığı an (sallanmanın en alt noktası) rastgele adım sesi çalar
    {
        steps.Play(source);
    }
}

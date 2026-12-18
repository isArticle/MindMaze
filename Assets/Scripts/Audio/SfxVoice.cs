using System;
using System.Collections;
using UnityEngine;

public class SfxVoice : MonoBehaviour
{
    private AudioSource source;
    private AudioLowPassFilter filter;

    public event Action<SfxVoice> OnFinished;

    private void Awake() // ses kaynağını ve alçak geçiren filtreyi alır
    {
        source = GetComponent<AudioSource>();
        filter = GetComponent<AudioLowPassFilter>();
    }

    public void Play(AudioClip clip, float volume, float pitch, float cutoff) // sesi verilen ayarlarla çalar, bitince havuza dönmek için haber verir
    {
        filter.cutoffFrequency = cutoff;
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.Play();
        StartCoroutine(FinishRoutine(clip.length / Mathf.Max(pitch, 0.1f) + 0.2f));
    }

    private IEnumerator FinishRoutine(float duration) // ses bitince havuza dönüş olayını bildirir
    {
        yield return new WaitForSeconds(duration);
        OnFinished?.Invoke(this);
    }
}

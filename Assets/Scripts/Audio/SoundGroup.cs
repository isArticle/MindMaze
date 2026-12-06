using System;
using UnityEngine;

[Serializable]
public class SoundGroup
{
    [SerializeField] private AudioClip[] clips;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;
    [Range(0f, 0.5f)]
    [SerializeField] private float pitchVariation = 0.08f;

    public SoundGroup() // varsayılan ayarlarla boş grup
    {
    }

    public SoundGroup(float defaultVolume, float defaultPitchVariation) // gruba özel başlangıç ses seviyesi ve ton farkı
    {
        volume = defaultVolume;
        pitchVariation = defaultPitchVariation;
    }

    public void Play(AudioSource source) // gruptan rastgele sesi kendi ses seviyesi ve ton farkıyla 2D çalar, ses yoksa atlar
    {
        AudioClip clip = PickRandom();

        if (clip == null)
        {
            return;
        }

        source.pitch = 1f + UnityEngine.Random.Range(-pitchVariation, pitchVariation);
        source.PlayOneShot(clip, volume);
    }

    public void PlayAt(Vector3 position) // gruptan rastgele sesi dünyada bir noktada 3D çalar, ses yoksa atlar
    {
        AudioClip clip = PickRandom();

        if (clip != null)
        {
            SpatialAudio.PlayAt(clip, position, volume, 1f + UnityEngine.Random.Range(-pitchVariation, pitchVariation));
        }
    }

    private AudioClip PickRandom() // listeden rastgele bir ses seçer, liste boşsa null verir
    {
        if (clips == null || clips.Length == 0)
        {
            return null;
        }

        return clips[UnityEngine.Random.Range(0, clips.Length)];
    }
}

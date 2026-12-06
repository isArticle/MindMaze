using System;
using UnityEngine;

public static class NoiseEmitter
{
    public static event Action<Vector3, float> OnNoise;

    public static void Emit(Vector3 position, float radius) // dünyada bir ses çıktığını bildirir; yarıçap içindeki yaratıklar duyar
    {
        OnNoise?.Invoke(position, radius);
    }
}

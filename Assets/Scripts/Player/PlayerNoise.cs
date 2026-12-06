using System;
using System.Collections;
using UnityEngine;

public class PlayerNoise : MonoBehaviour
{
    public static event Action OnSealHum;

    [SerializeField] private HeadBob headBob;
    [SerializeField] private PlayerController controller;
    [SerializeField] private Hands hands;
    [Tooltip("Koşarken her adımın duyulduğu yarıçap. Yürümek sessizdir.")]
    [SerializeField] private float runStepRadius = 12f;
    [SerializeField] private float dropRadius = 8f;
    [Tooltip("Elde mühür varken aralıklı uğultunun duyulduğu yarıçap.")]
    [SerializeField] private float sealHumRadius = 10f;
    [SerializeField] private float sealHumInterval = 4f;

    private void OnEnable() // adım ve eşya bırakma event'lerine abone olur, mühür uğultusu döngüsünü başlatır
    {
        headBob.OnStep += HandleStep;
        hands.OnItemDropped += HandleItemDropped;
        StartCoroutine(SealHumRoutine());
    }

    private void OnDisable() // abonelikleri bırakır
    {
        headBob.OnStep -= HandleStep;
        hands.OnItemDropped -= HandleItemDropped;
    }

    private void HandleStep() // koşarken atılan adım gürültü çıkarır
    {
        if (controller.IsSprinting)
        {
            NoiseEmitter.Emit(transform.position, runStepRadius);
        }
    }

    private void HandleItemDropped() // yere eşya bırakmak gürültü çıkarır
    {
        NoiseEmitter.Emit(transform.position, dropRadius);
    }

    private IEnumerator SealHumRoutine() // elde mühür varken aralıklarla uğuldar; yaratıklar duyar, ses yöneticisi uğultuyu çalar
    {
        WaitForSeconds wait = new WaitForSeconds(sealHumInterval);

        while (true)
        {
            yield return wait;

            if (HoldsSeal())
            {
                NoiseEmitter.Emit(transform.position, sealHumRadius);
                OnSealHum?.Invoke();
            }
        }
    }

    private bool HoldsSeal() // iki elden birinde mühür var mı
    {
        return hands.Get(Hand.Left) is SealData || hands.Get(Hand.Right) is SealData;
    }
}

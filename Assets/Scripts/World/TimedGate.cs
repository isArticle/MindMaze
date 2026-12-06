using System.Collections;
using UnityEngine;

public class TimedGate : MazeGate
{
    [SerializeField] private float openDuration = 30f;
    [SerializeField] private float closedDuration = 20f;
    [Tooltip("Geçitler aynı anda oynamasın diye ilk beklemeye eklenen en fazla rastgele süre.")]
    [SerializeField] private float startSpread = 20f;

    private void OnEnable() // açılıp kapanma döngüsünü başlatır
    {
        StartCoroutine(Cycle());
    }

    private void OnDisable() // döngüyü durdurur
    {
        StopAllCoroutines();
    }

    private IEnumerator Cycle() // belli aralıklarla geçidi kapatıp açar
    {
        yield return new WaitForSeconds(Random.value * startSpread);

        while (true)
        {
            yield return new WaitForSeconds(openDuration);
            yield return Close();
            yield return new WaitForSeconds(closedDuration);
            yield return Open();
        }
    }
}

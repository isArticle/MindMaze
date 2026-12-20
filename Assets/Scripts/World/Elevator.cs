using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Elevator : MonoBehaviour
{
    public static event Action<Vector3> OnOpened;
    public static event Action OnDescentStarted;
    public static event Action OnDescended;

    [SerializeField] private Transform leftDoor;
    [SerializeField] private Transform rightDoor;
    [Tooltip("Her kapı kanadı kapıdan bu kadar uzağa kayar (yerel uzayda).")]
    [SerializeField] private Vector3 doorTravel = new Vector3(0f, 0f, 1.1f);
    [SerializeField] private float doorDuration = 1.5f;
    [SerializeField] private GameObject finaleNote;
    [SerializeField] private Renderer indicator;
    [SerializeField] private Material closedMaterial;
    [SerializeField] private Material openMaterial;
    [SerializeField] private PlayerController controller;
    [SerializeField] private PlayerLook look;
    [SerializeField] private Image whiteFade;
    [SerializeField] private float descentDuration = 4f;
    [Tooltip("Kabinin içindeki yuva: son mühür buraya konunca asansör iner.")]
    [SerializeField] private SealSocket finalSocket;
    [Tooltip("Y odasındaki bu kadar mühür takılınca kapı açılır.")]
    [SerializeField] private int sealsToOpen = 2;

    private bool isOpen;
    private bool isDescending;
    private int placedOutside;
    private bool finalPlacedEarly;
    private Vector3 leftClosed;
    private Vector3 rightClosed;

    public static bool IsDescending { get; private set; }

    private void Awake() // kapılar kapalı, final notu gizli, beyaz perde saydam başlar
    {
        leftClosed = leftDoor.localPosition;
        rightClosed = rightDoor.localPosition;
        finaleNote.SetActive(false);
        indicator.sharedMaterial = closedMaterial;
        SetFade(0f);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken iniş durumunu sıfırlar
    {
        IsDescending = false;
    }

    private void OnEnable() // takılan mühürleri ve yeniden doğmayı dinler
    {
        SealSocket.OnSealPlaced += HandleSealPlaced;
        GameManager.OnRespawned += HandleRespawned;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        SealSocket.OnSealPlaced -= HandleSealPlaced;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void Descend() // asansörü indirir: kapılar kapanır, ekran beyaza döner, iniş biter
    {
        if (isOpen && !isDescending)
        {
            StartCoroutine(DescendRoutine());
        }
    }

    private void HandleSealPlaced(SealSocket socket) // son yuvaya mühür konunca (kapı henüz açık değilse açılınca) asansör iner, diğer yuvalarda yeterli mühür toplanınca kapı açılır
    {
        if (socket == finalSocket)
        {
            finalPlacedEarly = !isOpen;
            Descend();
            return;
        }

        placedOutside++;

        if (!isOpen && placedOutside >= sealsToOpen)
        {
            isOpen = true;
            finaleNote.SetActive(true);
            indicator.sharedMaterial = openMaterial;
            StartCoroutine(MoveDoors(true));
            OnOpened?.Invoke(transform.position);

            if (finalPlacedEarly)
            {
                Descend();
            }
        }
    }

    private IEnumerator DescendRoutine() // oyuncuyu durdurur, kapıları kapatır, ekranı beyaza çevirip inişi bildirir
    {
        isDescending = true;
        IsDescending = true;
        controller.SetMovementEnabled(false);
        look.SetLookEnabled(false);
        OnDescentStarted?.Invoke();
        yield return MoveDoors(false);

        for (float time = 0f; time < descentDuration; time += Time.deltaTime)
        {
            SetFade(time / descentDuration);
            yield return null;
        }

        SetFade(1f);
        OnDescended?.Invoke();
    }

    private void HandleRespawned() // iniş sırasında ölünce iniş iptal olur: perde açılır, kapılar yeniden açılır
    {
        if (!isDescending)
        {
            return;
        }

        StopAllCoroutines();
        isDescending = false;
        IsDescending = false;
        SetFade(0f);
        StartCoroutine(MoveDoors(true));
    }

    private IEnumerator MoveDoors(bool open) // kapı kanatlarını açar ya da kapatır
    {
        Vector3 leftGoal = open ? leftClosed - doorTravel : leftClosed;
        Vector3 rightGoal = open ? rightClosed + doorTravel : rightClosed;
        Vector3 leftStart = leftDoor.localPosition;
        Vector3 rightStart = rightDoor.localPosition;

        for (float time = 0f; time < doorDuration; time += Time.deltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, time / doorDuration);
            leftDoor.localPosition = Vector3.Lerp(leftStart, leftGoal, progress);
            rightDoor.localPosition = Vector3.Lerp(rightStart, rightGoal, progress);
            yield return null;
        }

        leftDoor.localPosition = leftGoal;
        rightDoor.localPosition = rightGoal;
    }

    private void SetFade(float alpha) // beyaz perdenin saydamlığını ayarlar
    {
        whiteFade.color = new Color(1f, 1f, 1f, alpha);
    }
}

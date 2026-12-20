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
    [Tooltip("Altara bu kadar mühür konunca kapı açılır.")]
    [SerializeField] private int sealsToOpen = 3;

    private bool isOpen;
    private bool isDescending;
    private Vector3 leftClosed;
    private Vector3 rightClosed;

    public static bool IsDescending { get; private set; }

    private void Awake() // kapılar kapalı, final notu gizli, beyaz perde saydam başlar, sahne yeniden yüklenince iniş durumu sıfırlanır
    {
        IsDescending = false;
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

    private void OnEnable() // takılan mühürleri, kabine girişi ve yeniden doğmayı dinler
    {
        SealSocket.OnSealPlaced += HandleSealPlaced;
        ElevatorEntry.OnPlayerEntered += Descend;
        GameManager.OnRespawned += HandleRespawned;
    }

    private void OnDisable() // dinlemeyi bırakır
    {
        SealSocket.OnSealPlaced -= HandleSealPlaced;
        ElevatorEntry.OnPlayerEntered -= Descend;
        GameManager.OnRespawned -= HandleRespawned;
    }

    private void Descend() // oyuncu açık kabine girince asansörü indirir: kapılar kapanır, ekran beyaza döner, iniş biter
    {
        if (isOpen && !isDescending)
        {
            StartCoroutine(DescendRoutine());
        }
    }

    private void HandleSealPlaced(SealSocket socket) // altarda yeterli mühür olunca kapı açılır
    {
        if (isOpen || SealSocket.CountFilled() < sealsToOpen)
        {
            return;
        }

        isOpen = true;
        finaleNote.SetActive(true);
        indicator.sharedMaterial = openMaterial;
        StartCoroutine(MoveDoors(true));
        OnOpened?.Invoke(transform.position);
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

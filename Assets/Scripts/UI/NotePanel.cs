using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class NotePanel : MonoBehaviour
{
    public static event Action<bool> OnReadingChanged;

    [SerializeField] private RectTransform paper;
    [SerializeField] private TMP_Text body;
    [SerializeField] private InputActionReference rightHandAction;
    [SerializeField] private InputActionReference leftHandAction;
    [SerializeField] private float slideDuration = 0.35f;
    [Tooltip("Kağıt kapalıyken ekranın ne kadar altında durur.")]
    [SerializeField] private float hiddenOffset = -1000f;

    public static bool IsReading { get; private set; }

    private string currentKey;
    private bool isOpen;
    private int openedFrame;
    private Coroutine slideRoutine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() // Play'e girerken okuma durumunu sıfırlar
    {
        IsReading = false;
    }

    private void Awake() // kağıt kapalı başlar
    {
        paper.gameObject.SetActive(false);
    }

    private void OnEnable() // not okuma ve dil event'lerine abone olur, kapatma tuşlarını açar
    {
        Note.OnRead += HandleRead;
        Localization.OnLanguageChanged += Refresh;
        rightHandAction.action.Enable();
        leftHandAction.action.Enable();
    }

    private void OnDisable() // abonelikleri bırakır, tuşları kapatır
    {
        Note.OnRead -= HandleRead;
        Localization.OnLanguageChanged -= Refresh;
        rightHandAction.action.Disable();
        leftHandAction.action.Disable();
    }

    private void Update() // kağıt açıkken E ya da Q'ya basılınca kapatır
    {
        bool pressed = rightHandAction.action.WasPressedThisFrame() || leftHandAction.action.WasPressedThisFrame();

        if (isOpen && pressed && Time.frameCount != openedFrame)
        {
            Close();
        }
    }

    private void HandleRead(string key) // notu açar: kağıt yüze doğru kalkar
    {
        currentKey = key;
        Refresh();

        if (isOpen)
        {
            return;
        }

        isOpen = true;
        openedFrame = Time.frameCount;
        paper.anchoredPosition = new Vector2(0f, hiddenOffset);
        paper.gameObject.SetActive(true);
        Slide(0f, false);
        IsReading = true;
        OnReadingChanged?.Invoke(true);
    }

    private void Close() // kağıdı indirip gizler
    {
        isOpen = false;
        Slide(hiddenOffset, true);
        IsReading = false;
        OnReadingChanged?.Invoke(false);
    }

    private void Refresh() // açık notun metnini seçili dilde yeniler
    {
        if (!string.IsNullOrEmpty(currentKey))
        {
            body.text = Localization.Get(currentKey);
        }
    }

    private void Slide(float targetY, bool hideAtEnd) // kağıdı hedef yüksekliğe kaydırır
    {
        if (slideRoutine != null)
        {
            StopCoroutine(slideRoutine);
        }

        slideRoutine = StartCoroutine(SlideRoutine(targetY, hideAtEnd));
    }

    private IEnumerator SlideRoutine(float targetY, bool hideAtEnd) // kağıt kayarken konumu yumuşakça değiştirir
    {
        float startY = paper.anchoredPosition.y;

        for (float time = 0f; time < slideDuration; time += Time.unscaledDeltaTime)
        {
            float eased = Mathf.SmoothStep(0f, 1f, time / slideDuration);
            paper.anchoredPosition = new Vector2(0f, Mathf.Lerp(startY, targetY, eased));
            yield return null;
        }

        paper.anchoredPosition = new Vector2(0f, targetY);
        paper.gameObject.SetActive(!hideAtEnd);
    }
}

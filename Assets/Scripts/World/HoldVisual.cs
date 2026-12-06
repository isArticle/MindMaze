using UnityEngine;

public class HoldVisual : MonoBehaviour
{
    [Tooltip("Basılı tutulurken hareket eden ya da büyüyen parça.")]
    [SerializeField] private Transform part;
    [Tooltip("Parçanın yerel uzaydaki kayma miktarı; ilerlemeye göre start ve end çarpanlarıyla uygulanır.")]
    [SerializeField] private Vector3 offset;
    [SerializeField] private float startFactor;
    [SerializeField] private float endFactor = 1f;
    [SerializeField] private float scaleStart = 1f;
    [SerializeField] private float scaleEnd = 1f;
    [Tooltip("İlerleme yokken parça gizli olur.")]
    [SerializeField] private bool hideAtZero;
    [Tooltip("Büyürken tabanı sabit kalır (yerdeki eşya zemine batmaz).")]
    [SerializeField] private bool keepBottom;

    private IInteractable owner;
    private bool isTargeted;
    private bool hasRest;
    private Vector3 restPosition;
    private Vector3 restScale;
    private float restBottom;
    private Renderer[] partRenderers;

    private void Awake() // bu objenin etkileşim bileşenini alır
    {
        owner = GetComponent<IInteractable>();
        partRenderers = part.GetComponentsInChildren<Renderer>(true);

        if (hideAtZero)
        {
            part.gameObject.SetActive(false);
        }
    }

    private void OnEnable() // hedef ve basılı tutma ilerlemesi event'lerine abone olur
    {
        PlayerInteractor.OnTargetChanged += HandleTargetChanged;
        PlayerInteractor.OnHoldProgressChanged += HandleProgress;
    }

    private void OnDisable() // abonelikleri bırakır
    {
        PlayerInteractor.OnTargetChanged -= HandleTargetChanged;
        PlayerInteractor.OnHoldProgressChanged -= HandleProgress;
    }

    private void HandleTargetChanged(Component target) // bakış bu objeden ayrılırsa parça eski haline döner
    {
        isTargeted = target != null && ReferenceEquals(target, owner);

        if (!isTargeted)
        {
            Apply(0f);
        }
    }

    private void HandleProgress(float progress) // bu obje hedefse tutma ilerlemesi parçada görünür
    {
        if (isTargeted)
        {
            Apply(progress);
        }
    }

    private float LowestPoint() // parçanın en alçak noktasının yüksekliğini verir
    {
        float lowest = float.MaxValue;

        foreach (Renderer each in partRenderers)
        {
            lowest = Mathf.Min(lowest, each.bounds.min.y);
        }

        return lowest;
    }

    private void Apply(float progress) // parçanın konumunu, ölçeğini ve görünürlüğünü ilerlemeye göre ayarlar
    {
        if (!hasRest)
        {
            if (progress <= 0f)
            {
                return;
            }

            hasRest = true;
            restPosition = part.localPosition;
            restScale = part.localScale;
            restBottom = LowestPoint();
        }

        part.localPosition = restPosition + offset * Mathf.Lerp(startFactor, endFactor, progress);
        part.localScale = restScale * Mathf.Lerp(scaleStart, scaleEnd, progress);

        if (keepBottom)
        {
            part.position += Vector3.up * (restBottom - LowestPoint());
        }

        if (hideAtZero)
        {
            part.gameObject.SetActive(progress > 0f);
        }
    }
}

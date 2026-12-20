using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractHighlight : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private TextMeshPro hint;
    [Tooltip("Basılı tutarken tuş yazısının çevresinde dolan halka.")]
    [SerializeField] private Image ring;
    [SerializeField] private float ringPadding = 0.12f;
    [SerializeField] private Color tint = new Color(1f, 0.85f, 0.5f);
    [Range(0f, 1f)]
    [SerializeField] private float tintAmount = 0.35f;
    [SerializeField] private float hintLift = 0.12f;
    [SerializeField] private float hintPullback = 0.2f;
    [SerializeField] private float referenceDistance = 3.5f;
    [SerializeField] private float minDistance = 0.3f;
    [SerializeField] private float fadeSpeed = 6f;
    [Range(0.1f, 1f)]
    [SerializeField] private float maxScreenWidth = 0.35f;

    private Camera viewCamera;
    private MaterialPropertyBlock block;
    private bool hintWanted;
    private Component target;
    private Bounds targetBounds;
    private string prompt = string.Empty;
    private Renderer[] glowing = Array.Empty<Renderer>();

    private void Awake() // malzeme özellik bloğunu oluşturur (alan tanımında oluşturulamaz) ve yazı genişliği için kamerayı alır
    {
        block = new MaterialPropertyBlock();
        viewCamera = cameraTransform.GetComponent<Camera>();

        if (viewCamera == null)
        {
            viewCamera = Camera.main;
        }
    }

    private void OnEnable() // yazıyı gizli başlatır, hedef, yazı ve ayar event'lerine abone olur
    {
        hint.alpha = 0f;
        hint.gameObject.SetActive(false);
        PlayerInteractor.OnTargetChanged += HandleTargetChanged;
        PlayerInteractor.OnPromptChanged += HandlePromptChanged;
        PlayerInteractor.OnHoldProgressChanged += HandleHoldProgress;
        GameSettings.OnChanged += Refresh;
    }

    private void OnDisable() // abonelikleri bırakır, parlamayı kaldırır
    {
        PlayerInteractor.OnTargetChanged -= HandleTargetChanged;
        PlayerInteractor.OnPromptChanged -= HandlePromptChanged;
        PlayerInteractor.OnHoldProgressChanged -= HandleHoldProgress;
        GameSettings.OnChanged -= Refresh;
        ClearGlow();
    }

    private void LateUpdate() // yazıyı yumuşakça açıp kapatır, bakılan noktanın üstüne koyar, oyuncuya çevirir ve ekranda hep aynı boyda tutar
    {
        if (!hint.gameObject.activeSelf)
        {
            return;
        }

        float goal = hintWanted ? 1f : 0f;
        hint.alpha = Mathf.MoveTowards(hint.alpha, goal, fadeSpeed * Time.unscaledDeltaTime);

        if (!hintWanted && hint.alpha <= 0f)
        {
            hint.gameObject.SetActive(false);
            return;
        }

        Vector3 position = HintPosition();
        float distance = Mathf.Max(Vector3.Distance(cameraTransform.position, position), minDistance);
        hint.transform.position = position;
        hint.transform.rotation = Quaternion.LookRotation(position - cameraTransform.position, Vector3.up);
        hint.transform.localScale = Vector3.one * (distance / referenceDistance);
        LimitWrapWidth();
    }

    private void LimitWrapWidth() // yazının satır genişliğini, referans mesafede ekranın maxScreenWidth oranını geçmeyecek şekilde sınırlar (uzun yazı alt satıra iner)
    {
        if (viewCamera == null)
        {
            return;
        }

        float halfFov = viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad;
        float visibleWidth = 2f * referenceDistance * Mathf.Tan(halfFov) * viewCamera.aspect;
        float wrapWidth = visibleWidth * maxScreenWidth;
        Vector2 size = hint.rectTransform.sizeDelta;

        if (Mathf.Abs(size.x - wrapWidth) > wrapWidth * 0.05f)
        {
            hint.rectTransform.sizeDelta = new Vector2(wrapWidth, size.y);
        }
    }

    private Vector3 HintPosition() // kameranın baktığı noktayı nesne sınırında bulur, oyuncuya doğru çekip biraz yukarı kaldırır (kafa kaldırmadan okunur)
    {
        Ray gaze = new Ray(cameraTransform.position, cameraTransform.forward);
        Vector3 point = targetBounds.IntersectRay(gaze, out float distance) ? gaze.GetPoint(distance) : targetBounds.ClosestPoint(gaze.GetPoint(Vector3.Distance(cameraTransform.position, targetBounds.center)));
        return point - gaze.direction * hintPullback + Vector3.up * hintLift;
    }

    private void HandleTargetChanged(Component newTarget) // bakılan nesne değişince parlamayı yeniler
    {
        target = newTarget;
        Refresh();
    }

    private void HandlePromptChanged(string text) // etkileşim yazısı değişince parlamayı ve işareti yeniler
    {
        prompt = text;
        Refresh();
    }

    private void Refresh() // etkileşilecek bir şey varsa nesneyi parlatır ve yanına tuş işareti koyar
    {
        ClearGlow();
        hintWanted = false;
        HandleHoldProgress(0f);

        if (target == null || string.IsNullOrEmpty(prompt))
        {
            return;
        }

        Renderer[] parts = target.GetComponentsInChildren<Renderer>();
        targetBounds = ApplyGlow(parts);
        bool hasBounds = parts.Length > 0;

        if (!hasBounds)
        {
            hasBounds = TryColliderBounds(out targetBounds);
        }

        if (hasBounds)
        {
            hint.text = KeysOf(prompt);
            SizeRing();
            hintWanted = true;
            hint.gameObject.SetActive(true);
        }
    }

    private void HandleHoldProgress(float progress) // basılı tutma ilerlemesini tuş yazısının çevresindeki halkada gösterir
    {
        if (ring == null)
        {
            return;
        }

        ring.fillAmount = Mathf.Clamp01(progress);
        ring.enabled = progress > 0f;
    }

    private void SizeRing() // halkayı tuş yazısının ölçüsüne göre büyütür (tek harfte daire, "Q / E" gibi uzun yazıda oval)
    {
        if (ring == null)
        {
            return;
        }

        Vector2 text = hint.GetPreferredValues(hint.text);
        float height = text.y + ringPadding * 2f;
        float width = Mathf.Max(text.x, text.y) + ringPadding * 2f;
        ring.rectTransform.sizeDelta = new Vector2(width, height);
    }

    private bool TryColliderBounds(out Bounds bounds) // görüntüsü olmayan hedefte (görünmez yuva) işaret yerini çarpıştırıcı kutusundan alır
    {
        Collider[] colliders = target.GetComponentsInChildren<Collider>();
        bounds = new Bounds(target.transform.position, Vector3.zero);

        foreach (Collider each in colliders)
        {
            bounds.Encapsulate(each.bounds);
        }

        return colliders.Length > 0;
    }

    private Bounds ApplyGlow(Renderer[] parts) // rengi olan parçaları sıcak renge doğru tonlar, tonlananları saklar, tüm parçaların sınırlarını verir
    {
        Bounds bounds = new Bounds(target.transform.position, Vector3.zero);
        List<Renderer> tinted = new List<Renderer>();

        foreach (Renderer part in parts)
        {
            bounds.Encapsulate(part.bounds);
            Material material = part.sharedMaterial;

            if (material != null && material.HasColor(BaseColorId))
            {
                part.GetPropertyBlock(block);
                block.SetColor(BaseColorId, Color.Lerp(material.GetColor(BaseColorId), tint, tintAmount));
                part.SetPropertyBlock(block);
                tinted.Add(part);
            }
        }

        glowing = tinted.ToArray();
        return bounds;
    }

    private void ClearGlow() // parlayan parçaları eski haline döndürür
    {
        foreach (Renderer part in glowing)
        {
            if (part != null)
            {
                part.SetPropertyBlock(null);
            }
        }

        glowing = Array.Empty<Renderer>();
    }

    private static string KeysOf(string text) // yazının tuş kısmını (" - " öncesi) verir, tuş yoksa tüm yazıyı verir
    {
        int split = text.IndexOf(" - ", StringComparison.Ordinal);
        return split > 0 ? text.Substring(0, split) : text;
    }
}

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InteractHighlight : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private TextMeshPro hint;
    [SerializeField] private Color tint = new Color(1f, 0.85f, 0.5f);
    [Range(0f, 1f)]
    [SerializeField] private float tintAmount = 0.35f;
    [SerializeField] private float hintHeight = 0.3f;

    private MaterialPropertyBlock block;
    private Component target;
    private string prompt = string.Empty;
    private Renderer[] glowing = Array.Empty<Renderer>();

    private void Awake() // malzeme özellik bloğunu oluşturur (alan tanımında oluşturulamaz)
    {
        block = new MaterialPropertyBlock();
    }

    private void OnEnable() // hedef, yazı ve ayar event'lerine abone olur
    {
        PlayerInteractor.OnTargetChanged += HandleTargetChanged;
        PlayerInteractor.OnPromptChanged += HandlePromptChanged;
        GameSettings.OnChanged += Refresh;
    }

    private void OnDisable() // abonelikleri bırakır, parlamayı kaldırır
    {
        PlayerInteractor.OnTargetChanged -= HandleTargetChanged;
        PlayerInteractor.OnPromptChanged -= HandlePromptChanged;
        GameSettings.OnChanged -= Refresh;
        ClearGlow();
    }

    private void LateUpdate() // tuş işaretini oyuncuya doğru çevirir
    {
        if (hint.gameObject.activeSelf)
        {
            hint.transform.rotation = Quaternion.LookRotation(hint.transform.position - cameraTransform.position, Vector3.up);
        }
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
        hint.gameObject.SetActive(false);

        if (target == null || string.IsNullOrEmpty(prompt))
        {
            return;
        }

        Renderer[] parts = target.GetComponentsInChildren<Renderer>();
        Bounds bounds = ApplyGlow(parts);

        if (!GameSettings.ClassicHud && parts.Length > 0)
        {
            hint.text = KeysOf(prompt);
            hint.transform.position = new Vector3(bounds.center.x, bounds.max.y + hintHeight, bounds.center.z);
            hint.gameObject.SetActive(true);
        }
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

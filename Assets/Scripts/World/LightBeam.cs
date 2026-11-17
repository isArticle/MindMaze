using UnityEngine;

public class LightBeam : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Transform player;
    [SerializeField] private MeshRenderer beamRenderer;
    [SerializeField] private float fadeSpeed = 0.5f;

    private MaterialPropertyBlock block;
    private Color fullColor;
    private float visibility;

    private void Awake() // materyalin tam rengini kaydeder, sütunu görünmez başlatır
    {
        block = new MaterialPropertyBlock();
        fullColor = beamRenderer.sharedMaterial.GetColor(BaseColorId);
        ApplyVisibility();
    }

    private void Update() // oyuncu base ışığının dışındaysa sütunu yavaşça açar, içindeyse yavaşça kapatır
    {
        bool playerInBase = LightSource.IsPointInRestoringLight(player.position);
        float target = playerInBase ? 0f : 1f;

        if (Mathf.Approximately(visibility, target))
        {
            return;
        }

        visibility = Mathf.MoveTowards(visibility, target, fadeSpeed * Time.deltaTime);
        ApplyVisibility();
    }

    private void ApplyVisibility() // sütunun saydamlığı buradan değişiyor, tamamen kapalıyken çizilmez
    {
        Color color = fullColor;
        color.a = fullColor.a * visibility;

        block.SetColor(BaseColorId, color);
        beamRenderer.SetPropertyBlock(block);
        beamRenderer.enabled = visibility > 0f;
    }
}

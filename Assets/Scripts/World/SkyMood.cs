using UnityEngine;

public class SkyMood : MonoBehaviour
{
    private static readonly int TopColorId = Shader.PropertyToID("_TopColor");
    private static readonly int HorizonColorId = Shader.PropertyToID("_HorizonColor");

    [SerializeField] private Light moonlight;
    [Tooltip("Tüm anılar yerine konunca gökyüzünün tepe, ufuk ve ay ışığı rengi.")]
    [SerializeField] private Color finalTopColor = new Color(0.06f, 0.01f, 0.02f);
    [SerializeField] private Color finalHorizonColor = new Color(0.28f, 0.05f, 0.05f);
    [SerializeField] private Color finalMoonColor = new Color(0.7f, 0.35f, 0.4f);
    [SerializeField] private float changeSpeed = 0.3f;

    private Material original;
    private Material instance;
    private Color baseTop;
    private Color baseHorizon;
    private Color baseMoon;
    private float shown;
    private float goal;

    private void Awake() // gökyüzü materyalinin kopyasını alır (asset bozulmasın), başlangıç renklerini saklar
    {
        original = RenderSettings.skybox;
        instance = new Material(original);
        RenderSettings.skybox = instance;
        baseTop = instance.GetColor(TopColorId);
        baseHorizon = instance.GetColor(HorizonColorId);
        baseMoon = moonlight != null ? moonlight.color : Color.black;
    }

    private void OnEnable() // takılan mühürleri dinler
    {
        SealSocket.OnSealPlaced += HandleSealPlaced;
    }

    private void OnDisable() // dinlemeyi bırakır, orijinal gökyüzünü geri koyar
    {
        SealSocket.OnSealPlaced -= HandleSealPlaced;
        RenderSettings.skybox = original;
        if (moonlight != null)
        {
            moonlight.color = baseMoon;
        }
    }

    private void HandleSealPlaced(SealSocket socket) // takılan mühür oranı gökyüzünün hedef kızarma oranı olur
    {
        goal = SealSocket.Total > 0 ? (float)SealSocket.CountFilled() / SealSocket.Total : 0f;
    }

    private void Update() // gökyüzü ve ay ışığı hedef orana doğru yavaşça kızarır
    {
        shown = Mathf.MoveTowards(shown, goal, changeSpeed * Time.deltaTime);
        instance.SetColor(TopColorId, Color.Lerp(baseTop, finalTopColor, shown));
        instance.SetColor(HorizonColorId, Color.Lerp(baseHorizon, finalHorizonColor, shown));
        if (moonlight != null)
        {
            moonlight.color = Color.Lerp(baseMoon, finalMoonColor, shown);
        }
    }
}

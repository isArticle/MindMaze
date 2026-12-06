using UnityEngine;

public class ChalkMark : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private int textureSize = 64;
    [SerializeField] private float worldSize = 0.5f;
    [SerializeField] private Color chalkColor = new Color(0.95f, 0.95f, 0.9f, 0.9f);

    private Sprite arrow;
    private Sprite cross;

    private void Awake() // ok ve çarpı simgelerini kodla çizer
    {
        arrow = CreateSprite(true);
        cross = CreateSprite(false);
    }

    public void Show(Vector3 point, Vector3 wallNormal, Vector3 along) // duvara yapışır: gidiş yönü duvara paralelse yön oku, değilse çarpı çizer
    {
        bool hasDirection = along.sqrMagnitude > 0.09f;
        Vector3 right = hasDirection ? along.normalized : Vector3.Cross(Vector3.up, wallNormal);
        Vector3 up = Vector3.Cross(wallNormal, right);

        sprite.sprite = hasDirection ? arrow : cross;
        transform.SetPositionAndRotation(point + wallNormal * 0.01f, Quaternion.LookRotation(wallNormal, up));
    }

    private Sprite CreateSprite(bool isArrow) // tebeşir çizgisini şeffaf bir dokuya çizip sprite yapar
    {
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        Color clear = new Color(chalkColor.r, chalkColor.g, chalkColor.b, 0f);

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                texture.SetPixel(x, y, isArrow ? ArrowPixel(x, y, clear) : CrossPixel(x, y, clear));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, textureSize, textureSize), new Vector2(0.5f, 0.5f), textureSize / worldSize);
    }

    private Color ArrowPixel(int x, int y, Color clear) // sağa bakan ok: gövde ve iki kanat
    {
        float u = (float)x / textureSize;
        float v = (float)y / textureSize;
        bool shaft = u > 0.1f && u < 0.9f && Mathf.Abs(v - 0.5f) < 0.04f;
        bool head = u > 0.6f && u < 0.92f && Mathf.Abs(Mathf.Abs(v - 0.5f) - (0.92f - u)) < 0.045f;
        return shaft || head ? chalkColor : clear;
    }

    private Color CrossPixel(int x, int y, Color clear) // iki çapraz çizgiden çarpı
    {
        float u = (float)x / textureSize;
        float v = (float)y / textureSize;
        bool onCross = u > 0.1f && u < 0.9f && (Mathf.Abs(u - v) < 0.045f || Mathf.Abs(u + v - 1f) < 0.045f);
        return onCross ? chalkColor : clear;
    }
}

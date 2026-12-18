using TMPro;
using UnityEngine;

public class HandwritingJitter : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float maxAngle = 6f;
    [SerializeField] private float maxShift = 0.08f;
    [SerializeField] private float scaleSpread = 0.12f;
    [SerializeField] private int seed = 1;

    private bool isApplying;

    private void OnEnable() // yazı değişince harfleri yeniden dağıtmak için TMP olayına abone olur ve ilk dağıtımı yapar
    {
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(HandleTextChanged);
        Apply();
    }

    private void OnDisable() // TMP olayından çıkar
    {
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(HandleTextChanged);
    }

    private void HandleTextChanged(Object changed) // kendi yazısı değiştiyse harfleri yeniden karıştırır
    {
        if (changed == text)
        {
            Apply();
        }
    }

    private void Apply() // her harfi sabit tohumla rastgele döndürür, kaydırır ve boyutlandırır (el yazısı gibi düzensiz)
    {
        if (isApplying || text == null)
        {
            return;
        }

        isApplying = true;
        text.ForceMeshUpdate();
        TMP_TextInfo info = text.textInfo;
        System.Random random = new System.Random(seed);

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo character = info.characterInfo[i];

            if (character.isVisible)
            {
                Distort(info.meshInfo[character.materialReferenceIndex].vertices, character.vertexIndex, random);
            }
        }

        text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        isApplying = false;
    }

    private void Distort(Vector3[] vertices, int start, System.Random random) // tek harfin dört köşesini kendi merkezi çevresinde döndürüp kaydırır
    {
        Vector3 center = (vertices[start] + vertices[start + 2]) / 2f;
        float size = (vertices[start + 2] - vertices[start]).magnitude;
        Quaternion rotation = Quaternion.Euler(0f, 0f, Spread(random) * maxAngle);
        Vector3 shift = new Vector3(Spread(random), Spread(random), 0f) * maxShift * size;
        float scale = 1f + Spread(random) * scaleSpread;

        for (int corner = 0; corner < 4; corner++)
        {
            Vector3 local = vertices[start + corner] - center;
            vertices[start + corner] = center + rotation * (local * scale) + shift;
        }
    }

    private float Spread(System.Random random) // -1 ile 1 arasında rastgele sayı verir
    {
        return (float)(random.NextDouble() * 2.0 - 1.0);
    }
}

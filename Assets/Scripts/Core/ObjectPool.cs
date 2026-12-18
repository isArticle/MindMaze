using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Transform parent;
    private readonly Queue<T> available = new Queue<T>();

    public Transform Parent => parent;

    public ObjectPool(T prefab, int initialSize, Transform parent) // havuzu kurar, başta istenen sayıda kopya hazırlar
    {
        this.prefab = prefab;
        this.parent = parent;

        for (int i = 0; i < initialSize; i++)
        {
            available.Enqueue(CreateInstance());
        }
    }

    public T Get(Vector3 position, Quaternion rotation) // havuzdan obje verir, istenen konuma koyup aktif eder
    {
        T item = available.Count > 0 ? available.Dequeue() : CreateInstance();

        item.transform.SetPositionAndRotation(position, rotation);
        item.gameObject.SetActive(true);
        return item;
    }

    public void Return(T item) // objeyi pasif yapıp havuza geri koyar
    {
        item.gameObject.SetActive(false);
        available.Enqueue(item);
    }

    private T CreateInstance() // havuz için yeni pasif bir kopya üretir
    {
        T item = Object.Instantiate(prefab, parent);
        item.gameObject.SetActive(false);
        return item;
    }
}

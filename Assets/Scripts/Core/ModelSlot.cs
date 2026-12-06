using UnityEngine;

public class ModelSlot : MonoBehaviour
{
    [Tooltip("Dış model (.fbx ya da prefab). Boşsa greybox görünür.")]
    [SerializeField] private GameObject model;
    [Tooltip("Modeli greybox boyuna sığdırır, tabanını ve ortasını hizalar.")]
    [SerializeField] private bool autoFit = true;
    [SerializeField] private float scale = 1f;
    [SerializeField] private Vector3 offset;
    [SerializeField] private Vector3 rotation;
    [Tooltip("Model gelince gizlenen greybox parçaları (kurulum aracı doldurur).")]
    [SerializeField] private Renderer[] greyboxRenderers;
    [SerializeField] private Transform modelInstance;

    public GameObject Model => model;
    public bool AutoFit => autoFit;
    public float Scale => scale;
    public Vector3 Offset => offset;
    public Vector3 Rotation => rotation;
    public Renderer[] GreyboxRenderers => greyboxRenderers;
    public Transform ModelInstance => modelInstance;
}

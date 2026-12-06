using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private float pitch;
    private bool lookEnabled = true;

    private void OnEnable() // bakış girdisini açar, imleci kilitler
    {
        lookAction.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable() // bakış girdisini kapatır
    {
        lookAction.action.Disable();
    }

    public void SetLookEnabled(bool enabled) // bakışı açıp kapatır
    {
        lookEnabled = enabled;
    }

    public void Face(Quaternion rotation) // gövdeyi verilen yöne çevirir, bakışı düzler
    {
        transform.rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f);
        pitch = 0f;
        cameraPivot.localRotation = Quaternion.identity;
    }

    private void Update() // fareyle gövdeyi ve kamerayı döndürür
    {
        if (!lookEnabled)
        {
            return;
        }

        Vector2 delta = lookAction.action.ReadValue<Vector2>() * sensitivity * GameSettings.MouseSensitivity;

        transform.Rotate(Vector3.up, delta.x);

        pitch -= delta.y;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}

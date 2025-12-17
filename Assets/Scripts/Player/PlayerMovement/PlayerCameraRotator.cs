using UnityEngine;
using Sirenix.OdinInspector;

public class PlayerCameraRotator : MonoBehaviour
{
    [Title("Mouse Settings")]
    [SerializeField, FoldoutGroup("Settings")]
    private float _mouseSensitivity = 2f;

    [Title("Rotation Limits")]
    [SerializeField, FoldoutGroup("Settings")]
    private float _minVerticalAngle = -85f;

    [SerializeField, FoldoutGroup("Settings")]
    private float _maxVerticalAngle = 85f;

    [Title("References")]
    [SerializeField, FoldoutGroup("Settings")]
    private Transform _playerBody;

    [Title("Options")]
    [SerializeField, FoldoutGroup("Settings")]
    private bool _invertY = false;

    [Title("Debug")]
    [SerializeField, FoldoutGroup("Debug"), ReadOnly]
    private float _currentVerticalRotation;

    private float _verticalRotation = 0f;

    private void Start()
    {
        LockCursor();

        // Auto-find player body if not assigned
        if (_playerBody == null)
        {
            _playerBody = transform.parent;
        }
    }

    private void Update()
    {
        HandleMouseLook();
    }

    private void HandleMouseLook()
    {
        // Read mouse input
        float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity;

        // Apply Y inversion if enabled
        if (_invertY)
        {
            mouseY = -mouseY;
        }

        // Accumulate and clamp vertical rotation
        _verticalRotation -= mouseY;
        _verticalRotation = Mathf.Clamp(_verticalRotation, _minVerticalAngle, _maxVerticalAngle);

        // Apply vertical rotation to camera (local space)
        ApplyVerticalRotation();

        // Apply horizontal rotation to player body
        ApplyHorizontalRotation(mouseX);

        _currentVerticalRotation = _verticalRotation;
    }

    private void ApplyVerticalRotation()
    {
        transform.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);
    }

    private void ApplyHorizontalRotation(float mouseX)
    {
        if (_playerBody != null)
        {
            _playerBody.Rotate(Vector3.up * mouseX);
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Getter function for current vertical rotation
    public float GetVerticalRotation()
    {
        return _verticalRotation;
    }

    // Getter function for sensitivity
    public float GetSensitivity()
    {
        return _mouseSensitivity;
    }

    // Allow external scripts to set sensitivity
    public void SetSensitivity(float sensitivity)
    {
        _mouseSensitivity = Mathf.Max(0.1f, sensitivity);
    }

    // Allow external scripts to unlock cursor (e.g., pause menu)
    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Relock cursor (e.g., resume from pause)
    public void LockCursorAgain()
    {
        LockCursor();
    }
}
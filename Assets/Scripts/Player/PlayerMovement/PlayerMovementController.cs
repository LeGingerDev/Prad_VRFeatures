using UnityEngine;
using Sirenix.OdinInspector;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementController : MonoBehaviour
{
    [Title("Movement Settings")]
    [SerializeField, FoldoutGroup("Settings")]
    private float _moveSpeed = 5f;

    [SerializeField, FoldoutGroup("Settings")]
    private float _sprintMultiplier = 1.5f;

    [Title("Gravity Settings")]
    [SerializeField, FoldoutGroup("Settings")]
    private float _gravity = -9.81f;

    [SerializeField, FoldoutGroup("Settings")]
    private float _groundedGravity = -2f;

    [Title("Ground Detection")]
    [SerializeField, FoldoutGroup("Settings")]
    private Transform _groundCheck;

    [SerializeField, FoldoutGroup("Settings")]
    private float _groundCheckRadius = 0.4f;

    [SerializeField, FoldoutGroup("Settings")]
    private LayerMask _groundLayer;

    [Title("Debug")]
    [SerializeField, FoldoutGroup("Debug"), ReadOnly]
    private bool _isGrounded;

    [SerializeField, FoldoutGroup("Debug"), ReadOnly]
    private Vector3 _currentVelocity;

    private CharacterController _characterController;
    private Vector3 _verticalVelocity;

    private void Awake()
    {
        CacheComponents();
    }

    private void Update()
    {
        HandleGroundCheck();
        HandleMovement();
        ApplyGravity();
    }

    private void CacheComponents()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void HandleGroundCheck()
    {
        if (_groundCheck != null)
        {
            _isGrounded = Physics.CheckSphere(_groundCheck.position, _groundCheckRadius, _groundLayer);
        }
        else
        {
            // Fallback to CharacterController's isGrounded (less reliable on slopes)
            _isGrounded = _characterController.isGrounded;
        }
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Calculate movement direction relative to player's facing direction (camera Y rotation)
        Vector3 moveDirection = CalculateMoveDirection(horizontal, vertical);

        // Apply sprint if shift is held
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? _moveSpeed * _sprintMultiplier : _moveSpeed;

        // Combine horizontal movement with vertical velocity
        Vector3 movement = moveDirection * currentSpeed + _verticalVelocity;

        // Move the character
        _characterController.Move(movement * Time.deltaTime);

        _currentVelocity = movement;
    }

    private Vector3 CalculateMoveDirection(float horizontal, float vertical)
    {
        // Movement relative to where player is facing (transform.forward already accounts for Y rotation)
        Vector3 direction = transform.right * horizontal + transform.forward * vertical;

        // Prevent faster diagonal movement
        direction = Vector3.ClampMagnitude(direction, 1f);

        return direction;
    }

    private void ApplyGravity()
    {
        if (_isGrounded && _verticalVelocity.y < 0)
        {
            // Apply small downward force to keep grounded
            _verticalVelocity.y = _groundedGravity;
        }
        else
        {
            // Apply gravity acceleration
            _verticalVelocity.y += _gravity * Time.deltaTime;
        }
    }

    // Getter function for external access to grounded state
    public bool GetIsGrounded()
    {
        return _isGrounded;
    }

    // Getter function for current velocity
    public Vector3 GetVelocity()
    {
        return _currentVelocity;
    }

    // Allow external scripts to add vertical velocity (e.g., jump system)
    public void AddVerticalVelocity(float velocity)
    {
        _verticalVelocity.y += velocity;
    }

    // Allow external scripts to set vertical velocity directly
    public void SetVerticalVelocity(float velocity)
    {
        _verticalVelocity.y = velocity;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_groundCheck != null)
        {
            Gizmos.color = _isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
        }
    }
#endif
}
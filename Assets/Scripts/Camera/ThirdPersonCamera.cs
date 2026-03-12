using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Distance")]
    public float defaultDistance = 5f;
    public float minDistance = 2f;
    public float maxDistance = 10f;
    public float scrollSpeed = 2f;

    [Header("Rotation")]
    public float mouseSensitivity = 2f;
    public float minPitch = -30f;
    public float maxPitch = 60f;

    [Header("Offset")]
    public Vector3 shoulderOffset = new Vector3(0.5f, 1.5f, 0f);

    [Header("Smoothing")]
    public float positionSmoothing = 0.1f;
    public float collisionPadding = 0.2f;

    [Header("Collision")]
    public LayerMask collisionMask = ~0;

    private float _yaw;
    private float _pitch = 15f;
    private float _currentDistance;
    private Vector2 _lookInput;
    private float _scrollInput;
    private Vector3 _smoothVelocity;

    void Start()
    {
        _currentDistance = defaultDistance;

        if (target != null)
        {
            Vector3 angles = transform.eulerAngles;
            _yaw = angles.y;
            _pitch = angles.x;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleInput();
        UpdateCameraPosition();
    }

    // --- Input ---

    public void OnLook(InputValue value)
    {
        _lookInput = value.Get<Vector2>();
    }

    public void OnScrollWheel(InputValue value)
    {
        _scrollInput = value.Get<Vector2>().y;
    }

    private void HandleInput()
    {
        _yaw += _lookInput.x * mouseSensitivity;
        _pitch -= _lookInput.y * mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

        // Scroll zoom
        if (Mathf.Abs(_scrollInput) > 0.01f)
        {
            _currentDistance -= _scrollInput * scrollSpeed * Time.deltaTime;
            _currentDistance = Mathf.Clamp(_currentDistance, minDistance, maxDistance);
        }
    }

    private void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);

        // Target position with shoulder offset
        Vector3 targetPos = target.position + target.TransformDirection(shoulderOffset);

        // Desired camera position behind the target
        Vector3 desiredPos = targetPos - rotation * Vector3.forward * _currentDistance;

        // Collision check
        float adjustedDistance = _currentDistance;
        if (Physics.Raycast(targetPos, desiredPos - targetPos, out RaycastHit hit,
            _currentDistance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            adjustedDistance = hit.distance - collisionPadding;
            adjustedDistance = Mathf.Max(adjustedDistance, minDistance * 0.5f);
        }

        Vector3 finalPos = targetPos - rotation * Vector3.forward * adjustedDistance;

        // Smooth follow
        transform.position = Vector3.SmoothDamp(transform.position, finalPos, ref _smoothVelocity, positionSmoothing);
        transform.LookAt(targetPos);
    }
}

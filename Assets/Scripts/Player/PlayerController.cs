using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float rotationSpeed = 10f;
    public float gravity = -20f;
    public float jumpHeight = 1.5f;

    [Header("Ground Check")]
    public float groundCheckRadius = 0.3f;
    public float groundCheckOffset = 0.1f;
    public LayerMask groundLayer = ~0;

    [Header("Animation")]
    public float animationSmoothing = 0.1f;

    private CharacterController _cc;
    private Animator _animator;
    private Transform _cameraTransform;

    private Vector2 _moveInput;
    private bool _runInput;
    private bool _jumpInput;
    private Vector3 _velocity;
    private bool _isGrounded;
    private float _currentSpeed;

    // Animator hashes
    private static readonly int AnimSpeed = Animator.StringToHash("Speed");
    private static readonly int AnimGrounded = Animator.StringToHash("Grounded");
    private static readonly int AnimJump = Animator.StringToHash("Jump");

    void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        _cameraTransform = Camera.main?.transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        CheckGround();
        HandleMovement();
        HandleGravityAndJump();
        UpdateAnimator();
    }

    // --- Input System callbacks ---

    public void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    public void OnSprint(InputValue value)
    {
        _runInput = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && _isGrounded)
            _jumpInput = true;
    }

    // --- Movement ---

    private void CheckGround()
    {
        Vector3 checkPos = transform.position + Vector3.down * groundCheckOffset;
        _isGrounded = Physics.CheckSphere(checkPos, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);

        if (_isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;
    }

    private void HandleMovement()
    {
        Vector3 inputDir = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;

        if (inputDir.sqrMagnitude < 0.01f)
        {
            _currentSpeed = Mathf.Lerp(_currentSpeed, 0f, Time.deltaTime * 10f);
            _cc.Move((_velocity) * Time.deltaTime);
            return;
        }

        // Camera-relative direction
        if (_cameraTransform != null)
        {
            Vector3 camForward = _cameraTransform.forward;
            Vector3 camRight = _cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();
            inputDir = camForward * inputDir.z + camRight * inputDir.x;
        }

        // Rotate towards movement direction
        Quaternion targetRot = Quaternion.LookRotation(inputDir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

        // Move
        float targetSpeed = _runInput ? runSpeed : walkSpeed;
        _currentSpeed = Mathf.Lerp(_currentSpeed, targetSpeed, Time.deltaTime * 10f);
        Vector3 move = inputDir * _currentSpeed + _velocity;
        _cc.Move(move * Time.deltaTime);
    }

    private void HandleGravityAndJump()
    {
        if (_jumpInput)
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            _jumpInput = false;
            _animator?.SetTrigger(AnimJump);
        }

        _velocity.y += gravity * Time.deltaTime;
    }

    private void UpdateAnimator()
    {
        if (_animator == null) return;
        _animator.SetFloat(AnimSpeed, _currentSpeed, animationSmoothing, Time.deltaTime);
        _animator.SetBool(AnimGrounded, _isGrounded);
    }
}

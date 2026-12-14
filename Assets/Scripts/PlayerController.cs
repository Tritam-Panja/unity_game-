using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Third-person CharacterController movement with coyote time, jump buffering,
/// variable jump height, moving/falling platform support, and Animator driving.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jumping & Gravity")]
    [SerializeField] private float jumpHeight = 2.1f;
    [SerializeField] private float gravity = -28f;
    [SerializeField] private float fallGravityMultiplier = 1.55f;
    [SerializeField] private float jumpCutMultiplier = 0.45f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("References & Effects")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private ParticleSystem landingDustPrefab;
    [SerializeField] private VirtualJoystick virtualJoystick;
    [SerializeField] private TouchJumpButton touchJumpButton;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    private CharacterController _controller;
    private float _verticalVelocity;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private float _footstepTimer;
    private bool _wasGrounded = true;
    private bool _isFrozen;
    private MovingPlatform _activePlatform;

    public float VerticalVelocity => _verticalVelocity;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (_isFrozen) return;

        Vector2 moveInput = ReadMoveInput();
        bool jumpPressed = ReadJumpPressed();
        bool jumpReleased = ReadJumpReleased();

        if (_controller.isGrounded)
        {
            if (!_wasGrounded && _verticalVelocity < -4f)
            {
                SpawnLandingDust();
                if (AudioManager.Instance != null) AudioManager.Instance.PlayLand();
            }

            _coyoteTimer = coyoteTime;
            if (_verticalVelocity < 0f) _verticalVelocity = -2f;
        }
        else
        {
            _coyoteTimer -= Time.deltaTime;
            _activePlatform = null;
        }
        _wasGrounded = _controller.isGrounded;

        if (jumpPressed) _jumpBufferTimer = jumpBufferTime;
        else _jumpBufferTimer -= Time.deltaTime;

        if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
        {
            _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
            _wasGrounded = false;
            _activePlatform = null;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
        }

        if (jumpReleased && _verticalVelocity > 0f)
        {
            _verticalVelocity *= jumpCutMultiplier;
        }

        Vector3 moveDir = GetCameraRelativeDirection(moveInput);
        if (moveDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }

        float activeGravity = _verticalVelocity < 0f ? gravity * fallGravityMultiplier : gravity;
        _verticalVelocity += activeGravity * Time.deltaTime;

        Vector3 platformDelta = (_controller.isGrounded && _activePlatform != null) ? _activePlatform.Delta : Vector3.zero;
        Vector3 velocity = moveDir * moveSpeed + Vector3.up * _verticalVelocity;
        _controller.Move(velocity * Time.deltaTime + platformDelta);

        if (animator != null)
        {
            animator.SetFloat(SpeedHash, moveInput.magnitude);
            animator.SetBool(IsGroundedHash, _controller.isGrounded);
        }

        // Subtle footsteps while grounded and moving
        if (_controller.isGrounded && moveInput.sqrMagnitude > 0.05f)
        {
            _footstepTimer -= Time.deltaTime;
            if (_footstepTimer <= 0f)
            {
                _footstepTimer = 0.32f;
                if (AudioManager.Instance != null) AudioManager.Instance.PlayFootstep();
            }
        }
        else
        {
            _footstepTimer = 0.08f;
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f)
        {
            _activePlatform = hit.collider.GetComponentInParent<MovingPlatform>();
            var falling = hit.collider.GetComponentInParent<FallingPlatform>();
            if (falling != null)
            {
                falling.TriggerFall();
            }
        }
    }

    public void Bounce(float height)
    {
        _verticalVelocity = Mathf.Sqrt(height * -2f * gravity);
        _wasGrounded = false;
        _activePlatform = null;
    }

    public void SetFrozen(bool frozen)
    {
        _isFrozen = frozen;
        if (frozen && animator != null)
        {
            animator.SetFloat(SpeedHash, 0f);
        }
    }

    public void RespawnAt(Vector3 position)
    {
        _verticalVelocity = 0f;
        _coyoteTimer = 0f;
        _jumpBufferTimer = 0f;
        _wasGrounded = false;
        _activePlatform = null;

        _controller.enabled = false;
        transform.position = position;
        _controller.enabled = true;
    }

    private void SpawnLandingDust()
    {
        if (landingDustPrefab != null)
        {
            EffectPool.Spawn(landingDustPrefab, transform.position + Vector3.up * 0.05f);
        }
    }

    private Vector2 ReadMoveInput()
    {
        Vector2 input = Vector2.zero;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1f;
        }

        if (virtualJoystick != null)
        {
            input += virtualJoystick.Direction;
        }

        return input.sqrMagnitude > 1f ? input.normalized : input;
    }

    private bool ReadJumpPressed()
    {
        bool kbPressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool touchPressed = touchJumpButton != null && touchJumpButton.ConsumePressed();
        return kbPressed || touchPressed;
    }

    private bool ReadJumpReleased()
    {
        bool kbReleased = Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame;
        bool touchReleased = touchJumpButton != null && touchJumpButton.ConsumeReleased();
        return kbReleased || touchReleased;
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (input.sqrMagnitude < 0.001f) return Vector3.zero;

        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        return (forward * input.y + right * input.x).normalized;
    }
}

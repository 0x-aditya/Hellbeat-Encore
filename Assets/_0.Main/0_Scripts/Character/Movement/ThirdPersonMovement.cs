using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMovement : ScriptLibrary.Inputs.Vector2Input
{
    private static readonly int XMovement = Animator.StringToHash("XMovement");
    private static readonly int DashTrigger = Animator.StringToHash("Dash"); // optional

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Dash")]
    [SerializeField] private KeyCode dashKey = KeyCode.LeftShift;
    [SerializeField] private float dashSpeed = 14f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.8f;

    [Header("Camera")]
    [SerializeField] private Transform _cameraTransform;

    private Animator animator;
    private CharacterController _controller;
    private Vector3 _velocity;
    private float Horizontal => VectorInput.x;
    private float Vertical => VectorInput.y;

    private bool _isDashing;
    private float _dashTimer;
    private float _nextDashTime;
    private Vector3 _dashDirection;

    [NonSerialized] public bool canMove = true;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("No animator component found for: " + gameObject.name);
        }

        if (_cameraTransform == null)
        {
            Debug.LogError("No camera transform found for: " + gameObject.name);
        }
    }

    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        if (!canMove)
        {
            _isDashing = false;
            animator.SetFloat(XMovement, 0f);
            ApplyGravity();
            return;
        }

        // Camera-relative input direction
        Vector3 cameraForward = _cameraTransform.forward;
        Vector3 cameraRight = _cameraTransform.right;
        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection = cameraForward * Vertical + cameraRight * Horizontal;
        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }

        // Start a dash
        if (!_isDashing && Input.GetKeyDown(dashKey) && Time.time >= _nextDashTime)
        {
            StartDash(moveDirection);
        }

        if (_isDashing)
        {
            HandleDash();
            ApplyGravity();
            return;
        }

        // Normal walking
        _controller.Move(moveDirection * walkSpeed * Time.deltaTime);

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        animator.SetFloat(XMovement, moveDirection.magnitude);

        ApplyGravity();
    }

    void StartDash(Vector3 inputDirection)
    {
        // Dash where the player is pushing; if standing still, dash forward
        _dashDirection = inputDirection.sqrMagnitude > 0.01f
            ? inputDirection.normalized
            : transform.forward;

        _isDashing = true;
        _dashTimer = dashDuration;
        _nextDashTime = Time.time + dashCooldown;

        // Face the dash direction instantly
        transform.rotation = Quaternion.LookRotation(_dashDirection);

        if (animator != null) animator.SetTrigger(DashTrigger);
    }

    void HandleDash()
    {
        _controller.Move(_dashDirection * dashSpeed * Time.deltaTime);

        _dashTimer -= Time.deltaTime;
        if (_dashTimer <= 0f)
        {
            _isDashing = false;
        }
    }

    void ApplyGravity()
    {
        if (_controller.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }

        _velocity.y += gravity * Time.deltaTime;

        _controller.Move(_velocity * Time.deltaTime);
    }
}
using UnityEngine;
[RequireComponent(typeof(CharacterController))] //unity will refuse this script to run without a charactercontroller

public class PlayerMovement : MonoBehaviour, IKnockbackable
{
    [SerializeField] private float _lowGravityMultiplier = 0.5f;
    [SerializeField] private float _lowGravityDuration = 3.5f;
    [SerializeField] private float _knockbackDrag = 12f;
    private Vector3 _knockbackVelocity;
    private float _lowGravityEndTime;

    private InputSystem_Actions _actions;
    [SerializeField] private float _moveSpeed = 5f;
    private CharacterController _controller;
    [SerializeField] private float _gravity = -20f;
    private float _verticalVelocity;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _lookSensitivity = 0.1f;
    [SerializeField] private float _jumpHeight = 1.2f;

    private float _pitch;
    public void ApplyKnockback(Vector3 velocity)
    {
        _verticalVelocity = Mathf.Max(_verticalVelocity, velocity.y);
        _knockbackVelocity += new Vector3(velocity.x, 0f, velocity.z);
        _lowGravityEndTime = Time.time + _lowGravityDuration;
    }

    void Awake()
    {
        _actions = new InputSystem_Actions();
        _controller = GetComponent<CharacterController>();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        _actions.Player.Enable();
    }

    private void OnDisable()
    {
        _actions.Player.Disable();
    }

    private void OnDestroy()
    {
        _actions.Dispose();
    }

    void Update()
    {
        float gravity = Time.time < _lowGravityEndTime ? _gravity * _lowGravityMultiplier : _gravity;

        Vector2 lookInput = _actions.Player.Look.ReadValue<Vector2>();
        transform.Rotate(0f, lookInput.x * _lookSensitivity, 0f);
        _pitch -= lookInput.y * _lookSensitivity;
        _pitch = Mathf.Clamp(_pitch, -85f, 85f);
        _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

        Vector2 moveInput = _actions.Player.Move.ReadValue<Vector2>();
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        if (_controller.isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;
        else
            _verticalVelocity += gravity * Time.deltaTime;

        if (_controller.isGrounded && _actions.Player.Jump.WasPressedThisFrame())
            _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);

        Vector3 velocity = move * _moveSpeed;
        velocity.y = _verticalVelocity;
        velocity += _knockbackVelocity;
        _knockbackVelocity = Vector3.MoveTowards(_knockbackVelocity, Vector3.zero, _knockbackDrag * Time.deltaTime);
        _controller.Move(velocity * Time.deltaTime);
    }
}

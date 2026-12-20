using UnityEngine;
[RequireComponent(typeof(CharacterController))] //unity will refuse this script to run without a charactercontroller

public class PlayerMovement : MonoBehaviour
{
    private InputSystem_Actions _actions;
    [SerializeField] private float _moveSpeed = 5f;
    private CharacterController _controller;
    [SerializeField] private float _gravity = -20f;
    private float _verticalVelocity;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _lookSensitivity = 0.1f;
    [SerializeField] private float _jumpHeight = 1.2f;

    private float _pitch;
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
            _verticalVelocity += _gravity * Time.deltaTime;

        if (_controller.isGrounded && _actions.Player.Jump.WasPressedThisFrame())
            _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);

        Vector3 velocity = move * _moveSpeed;
        velocity.y = _verticalVelocity;
        _controller.Move(velocity * Time.deltaTime);
    }
}

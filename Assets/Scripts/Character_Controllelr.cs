using UnityEngine;
using UnityEngine.InputSystem;

public class Character_Controller : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float lookSensitivity = 0.2f;

    [Header("References")]
    [Header("References")]
    public Transform cameraTransform;

    private CharacterController _controller;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private float _verticalRotation = 0f;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
         
        Cursor.lockState = CursorLockMode.Locked;
    }

     
    public void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        _lookInput = context.ReadValue<Vector2>();
    }

    void Update()
    {
        HandleRotation();
        HandleMovement();
    }

    void HandleRotation()
    {
        
        float mouseX = _lookInput.x * lookSensitivity;
        transform.Rotate(Vector3.up * mouseX);

        
        float mouseY = _lookInput.y * lookSensitivity;
        _verticalRotation -= mouseY;
        _verticalRotation = Mathf.Clamp(_verticalRotation, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(_verticalRotation, 0, 0);
    }

    void HandleMovement()
    {
         
        Vector3 move = transform.right * _moveInput.x + transform.forward * _moveInput.y;
        _controller.Move(move * moveSpeed * Time.deltaTime);

        
        if (!_controller.isGrounded)
        {
            _controller.Move(Vector3.down * 9.81f * Time.deltaTime);
        }
    }
}

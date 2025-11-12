

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class FirstPersonController : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Camera")]
    public Camera playerCamera;
    public float fov = 60f;
    public bool invertY = false;
    public float lookSensitivity = 1.5f;
    public float maxLookAngle = 80f;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 2.5f;
    public float jumpForce = 5f;
    public float maxVelocityChange = 10f;
    

    [Header("Crouch Settings")]
    public bool holdToCrouch = true;
    public float crouchHeight = 0.75f;
    private Vector3 originalScale;
    private bool isCrouching = false;

    [Header("Sprint Settings")]
    public bool unlimitedSprint = true;
    private bool isSprinting = false;

    [Header("Headbob")]
    public bool enableHeadbob = true;
    public Transform headBobJoint;
    public float bobSpeed = 10f;
    public Vector3 bobAmount = new Vector3(0.05f, 0.05f, 0);
    private Vector3 jointOriginalPos;
    private float bobTimer;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool isGrounded;

    private float xRotation = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        originalScale = transform.localScale;
        if (headBobJoint) jointOriginalPos = headBobJoint.localPosition;
        if (playerCamera) playerCamera.fieldOfView = fov;
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {
        HandleLook();
        HandleHeadbob();
    }

    private void FixedUpdate()
    {
        CheckGround();
        HandleMovement();
    }

    #region Input Callbacks
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            Jump();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        isSprinting = context.ReadValueAsButton();
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (holdToCrouch)
        {
            if (context.performed)
                StartCrouch();
            else if (context.canceled)
                StopCrouch();
        }
        else if (context.performed)
        {
            if (isCrouching)
                StopCrouch();
            else
                StartCrouch();
        }
    }
    #endregion

    #region Movement Logic
    private void HandleMovement()
    {
        Vector3 inputDir = new Vector3(moveInput.x, 0, moveInput.y);
        Vector3 moveDir = transform.TransformDirection(inputDir).normalized;

        float targetSpeed = walkSpeed;
        if (isCrouching) targetSpeed = crouchSpeed;
        if (isSprinting && !isCrouching) targetSpeed = sprintSpeed;

        Vector3 targetVelocity = moveDir * targetSpeed;
        Vector3 velocity = rb.linearVelocity;
        Vector3 velocityChange = targetVelocity - velocity;
        velocityChange.y = 0f;

        velocityChange.x = Mathf.Clamp(velocityChange.x, -maxVelocityChange, maxVelocityChange);
        velocityChange.z = Mathf.Clamp(velocityChange.z, -maxVelocityChange, maxVelocityChange);

        rb.AddForce(velocityChange, ForceMode.VelocityChange);
    }

    private void Jump()
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void CheckGround() 
    { 
        Vector3 origin = new Vector3(transform.position.x, transform.position.y - (transform.localScale.y * .5f), transform.position.z); 
        Vector3 direction = transform.TransformDirection(Vector3.down); float distance = .75f; 
        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance)) 
        { 
            Debug.DrawRay(origin, direction * distance, Color.red); isGrounded = true;
        } 
        else
        { 
            isGrounded = false;
        }
    }
    #endregion

    #region Look Logic
    private void HandleLook()
    {
        if (playerCamera == null) return;

        float mouseX = lookInput.x * lookSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * lookSensitivity * Time.deltaTime * (invertY ? 1 : -1);

        xRotation += mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
    #endregion

    #region Crouch Logic
    private void StartCrouch()
    {
        transform.localScale = new Vector3(originalScale.x, crouchHeight, originalScale.z);
        isCrouching = true;
    }

    private void StopCrouch()
    {
        transform.localScale = originalScale;
        isCrouching = false;
    }
    #endregion

    #region Headbob Logic
    private void HandleHeadbob()
    {
        if (!enableHeadbob || headBobJoint == null) return;

        bool isMoving = moveInput.magnitude > 0.1f && isGrounded;
        if (isMoving)
        {
            float bobFactor = isSprinting ? bobSpeed * 1.5f : (isCrouching ? bobSpeed * 0.5f : bobSpeed);
            bobTimer += Time.deltaTime * bobFactor;

            headBobJoint.localPosition = jointOriginalPos + new Vector3(
                Mathf.Sin(bobTimer) * bobAmount.x,
                Mathf.Cos(bobTimer * 2) * bobAmount.y,
                0
            );
        }
        else
        {
            bobTimer = 0;
            headBobJoint.localPosition = Vector3.Lerp(headBobJoint.localPosition, jointOriginalPos, Time.deltaTime * bobSpeed);
        }
    }
    #endregion
}

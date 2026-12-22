using UnityEngine;

public class MobilePlayerController : MonoBehaviour
{
    public VirtualJoystick joystick;
    public CharacterController controller;
    public Transform cameraTransform;

    [Header("Movement")]
    public float moveSpeed = 4f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;

    [Header("Jump")]
    public float jumpHeight = 1.8f;
    public float jumpBufferTime = 0.15f;

    [Header("Camera Rotation")]
    public float cameraYaw = 0f;
    public float cameraPitch = 25f;
    public float cameraSensitivity = 0.15f;
    public float minPitch = 10f;
    public float maxPitch = 60f;

    [Header("Camera Follow")]
    public float cameraDistance = 6f;
    public float cameraLookHeight = 1.3f;
    public float cameraSmoothSpeed = 10f;

    private float verticalVelocity;
    private float jumpBufferCounter;

    private void Start()
    {
        if (controller == null)
            controller = GetComponent<CharacterController>();

        if (cameraTransform != null)
            cameraYaw = cameraTransform.eulerAngles.y;
    }

    private void Update()
    {
        if (jumpBufferCounter > 0f)
            jumpBufferCounter -= Time.deltaTime;

        float h = joystick != null ? joystick.Horizontal : 0f;
        float v = joystick != null ? joystick.Vertical : 0f;

        Quaternion cameraYawRotation = Quaternion.Euler(0f, cameraYaw, 0f);

        Vector3 cameraForward = cameraYawRotation * Vector3.forward;
        Vector3 cameraRight = cameraYawRotation * Vector3.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection = cameraForward * v + cameraRight * h;

        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (jumpBufferCounter > 0f)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpBufferCounter = 0f;
            }
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 move = moveDirection * moveSpeed;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }

    private void LateUpdate()
    {
        if (cameraTransform == null)
            return;

        cameraPitch = Mathf.Clamp(cameraPitch, minPitch, maxPitch);

        Quaternion cameraRotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);

        Vector3 targetPoint = transform.position + Vector3.up * cameraLookHeight;
        Vector3 desiredPosition = targetPoint + cameraRotation * new Vector3(0f, 0f, -cameraDistance);

        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            desiredPosition,
            cameraSmoothSpeed * Time.deltaTime
        );

        cameraTransform.LookAt(targetPoint);
    }

    public void Jump()
    {
        jumpBufferCounter = jumpBufferTime;
    }

    public void AddCameraInput(Vector2 dragDelta)
    {
        cameraYaw += dragDelta.x * cameraSensitivity;
        cameraPitch -= dragDelta.y * cameraSensitivity;

        cameraPitch = Mathf.Clamp(cameraPitch, minPitch, maxPitch);
    }
}
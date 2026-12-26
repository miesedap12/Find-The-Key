using UnityEngine;

/// <summary>
/// Kontrol first-person: gerak WASD, lari (Shift), lompat (Space), lihat dengan mouse,
/// goyangan kamera saat berjalan, dan suara langkah kaki.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Gerak")]
    [SerializeField] private float walkSpeed = 3.8f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float jumpHeight = 0.9f;
    [SerializeField] private float gravity = -20f;

    [Header("Kamera")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float maxLookAngle = 85f;

    private CharacterController controller;
    private float pitch;
    private Vector3 velocity;
    private Vector3 camBasePos;
    private float bobTimer;
    private float stepDistance;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraTransform = cam.transform;
        }
        if (cameraTransform != null) camBasePos = cameraTransform.localPosition;
    }

    private void Update()
    {
        if (!GameManager.IsPlaying) return;
        HandleLook();
        HandleMovement();
        HandleBobAndSteps();
    }

    private void HandleLook()
    {
        Vector2 look = InputHelper.Look * GameSettings.MouseSensitivity;

        transform.Rotate(Vector3.up * look.x);

        pitch = Mathf.Clamp(pitch - look.y, -maxLookAngle, maxLookAngle);
        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        Vector2 input = InputHelper.Move;
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        float speed = InputHelper.SprintHeld ? sprintSpeed : walkSpeed;

        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        if (controller.isGrounded && InputHelper.JumpPressed)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;

        controller.Move((move * speed + Vector3.up * velocity.y) * Time.deltaTime);
    }

    private void HandleBobAndSteps()
    {
        if (cameraTransform == null) return;

        Vector3 v = controller.velocity;
        v.y = 0f;
        float horizontalSpeed = v.magnitude;
        bool sprinting = InputHelper.SprintHeld;
        bool moving = controller.isGrounded && horizontalSpeed > 0.5f;

        if (moving)
        {
            bobTimer += Time.deltaTime * (sprinting ? 12f : 9f);
            stepDistance += horizontalSpeed * Time.deltaTime;
            float stride = sprinting ? 2.3f : 1.8f;
            if (stepDistance >= stride)
            {
                stepDistance = 0f;
                AudioFX.Play("step", transform.position, 0.45f);
            }
        }

        float targetY = camBasePos.y + (moving ? Mathf.Sin(bobTimer) * 0.035f : 0f);
        Vector3 p = cameraTransform.localPosition;
        p.y = Mathf.Lerp(p.y, targetY, 12f * Time.deltaTime);
        cameraTransform.localPosition = p;
    }
}

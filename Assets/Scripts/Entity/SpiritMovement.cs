
using UnityEngine;

public class SpiritMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpiritInputReader inputReader;
    [SerializeField] private Transform cameraTransform;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f;

    [Header("Camera")]
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 3f, -5f);
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 70f;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        if (cameraTransform == null)
            return;

        cameraTransform.localPosition = cameraOffset;
        Vector3 angles = cameraTransform.localEulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        if (pitch > 180f)
            pitch -= 360f;
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 input = inputReader.MoveInput;

        Vector2 look = inputReader.LookInput;
        yaw += look.x * lookSensitivity;
        pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, minPitch, maxPitch);
        cameraTransform.localRotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 movement =
            (forward * input.y) +
            (right * input.x);

        if (inputReader.IsAscending)
            movement += Vector3.up;

        if (inputReader.IsDescending)
            movement += Vector3.down;

        movement = Vector3.ClampMagnitude(movement, 1f);

        transform.position +=
            movement * moveSpeed * Time.deltaTime;
    }

    public void SetAtPlayer(Transform player)
    {
        if (player == null)
            return;

        transform.position = player.position;
        yaw = player.eulerAngles.y;
        pitch = 15f;
        if (cameraTransform != null)
        {
            cameraTransform.localPosition = cameraOffset;
            cameraTransform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}

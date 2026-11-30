
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float sprintSpeed = 4.5f;
    [SerializeField] private float crouchSpeed = 1.2f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;
    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1.2f;
    [SerializeField] private float crouchTransitionSpeed = 8f;

    private float standingHeight;
    public bool IsMoving =>
    inputReader.MoveInput.sqrMagnitude > 0.01f;

    public bool IsCrouching =>
        inputReader.IsCrouching;

    public bool IsSprinting =>
        IsMoving && !IsCrouching && inputReader.IsSprinting;
private Vector3 standingCenter;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
        standingCenter = controller.center;
    }

    private void Update()
    {
        HandleCrouch();
        HandleMovement();
    }


private void HandleMovement()
{
    Vector2 input = inputReader.MoveInput;

    // Movimiento relativo a la cámara
    Vector3 forward = cameraTransform.forward;
    Vector3 right = cameraTransform.right;

    forward.y = 0f;
    right.y = 0f;

    forward.Normalize();
    right.Normalize();

    Vector3 direction = forward * input.y + right * input.x;

    // Seleccionar velocidad
    float speed = inputReader.IsCrouching
        ? crouchSpeed
        : inputReader.IsSprinting
            ? sprintSpeed
            : walkSpeed;

    // Movimiento sin rotación del personaje
    if (direction.sqrMagnitude > 1f)
        direction.Normalize();

    Vector3 movement = direction * speed;

    // Gravedad
    if (controller.isGrounded && verticalVelocity.y < 0f)
        verticalVelocity.y = -2f;

    verticalVelocity.y += gravity * Time.deltaTime;

    movement.y = verticalVelocity.y;

    controller.Move(movement * Time.deltaTime);
}

private void HandleCrouch()
{
    float targetHeight = inputReader.IsCrouching
        ? crouchHeight
        : standingHeight;

    controller.height = Mathf.Lerp(
        controller.height,
        targetHeight,
        crouchTransitionSpeed * Time.deltaTime
    );

    float centerOffset =
        (standingHeight - controller.height) / 2f;

    controller.center = new Vector3(
        standingCenter.x,
        standingCenter.y - centerOffset,
        standingCenter.z
    );
}

}


using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform visualRoot;
    [SerializeField, Min(0f)] private float visualTurnSpeed = 720f;

    [Header("Animation")]
    [Tooltip("0 uses Rig_Walk_Loop; 1 uses Rig_Walk_Formal_Loop.")]
    [SerializeField, Range(0, 1)] private int walkStyle;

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
    private bool hasCrouchParameter;
    private bool hasMoveSpeedParameter;
    private bool hasSprintParameter;
    private bool hasWalkStyleParameter;
    private static readonly int CrouchParameter = Animator.StringToHash("Crouch");
    private static readonly int MoveSpeedParameter = Animator.StringToHash("MoveSpeed");
    private static readonly int SprintParameter = Animator.StringToHash("Sprint");
    private static readonly int WalkStyleParameter = Animator.StringToHash("WalkStyle");

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        if (visualRoot == null && animator != null)
            visualRoot = animator.transform;

        if (animator != null)
        {
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.nameHash == CrouchParameter && parameter.type == AnimatorControllerParameterType.Bool)
                    hasCrouchParameter = true;
                else if (parameter.nameHash == MoveSpeedParameter && parameter.type == AnimatorControllerParameterType.Float)
                    hasMoveSpeedParameter = true;
                else if (parameter.nameHash == SprintParameter && parameter.type == AnimatorControllerParameterType.Bool)
                    hasSprintParameter = true;
                else if (parameter.nameHash == WalkStyleParameter && parameter.type == AnimatorControllerParameterType.Int)
                    hasWalkStyleParameter = true;
            }
        }

        standingHeight = controller.height;
        standingCenter = controller.center;
    }

    private void Update()
    {
        HandleCrouch();
        HandleMovement();
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (animator == null || inputReader == null)
            return;

        if (hasCrouchParameter)
            animator.SetBool(CrouchParameter, IsCrouching);
        if (hasMoveSpeedParameter)
            animator.SetFloat(MoveSpeedParameter, Mathf.Clamp01(inputReader.MoveInput.magnitude));
        if (hasSprintParameter)
            animator.SetBool(SprintParameter, IsSprinting);
        if (hasWalkStyleParameter)
            animator.SetInteger(WalkStyleParameter, walkStyle);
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

    RotateVisualTowards(direction);

    Vector3 movement = direction * speed;

    // Gravedad
    if (controller.isGrounded && verticalVelocity.y < 0f)
        verticalVelocity.y = -2f;

    verticalVelocity.y += gravity * Time.deltaTime;

    movement.y = verticalVelocity.y;

    controller.Move(movement * Time.deltaTime);
}

private void RotateVisualTowards(Vector3 direction)
{
    if (visualRoot == null || direction.sqrMagnitude < 0.0001f)
        return;

    Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
    visualRoot.rotation = Quaternion.RotateTowards(
        visualRoot.rotation,
        targetRotation,
        visualTurnSpeed * Time.deltaTime
    );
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

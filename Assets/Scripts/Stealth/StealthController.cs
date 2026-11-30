
using UnityEngine;

public class StealthController : MonoBehaviour
{
    public enum StealthState
    {
        Idle,
        Walking,
        Running,
        Crouching
    }

    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Visibility Values")]
    [Range(0f, 1f)]
    [SerializeField] private float idleVisibility = 0.25f;

    [Range(0f, 1f)]
    [SerializeField] private float walkingVisibility = 0.55f;

    [Range(0f, 1f)]
    [SerializeField] private float runningVisibility = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float crouchingVisibility = 0.3f;

    [SerializeField] private StealthState currentState;
    public StealthState CurrentState => currentState;

    public float CurrentVisibility { get; private set; }

    private void Update()
    {
        UpdateStealthState();
    }

    private void UpdateStealthState()
    {
        if (playerMovement.IsCrouching)
        {
            SetState(
                StealthState.Crouching,
                crouchingVisibility
            );
        }
        else if (playerMovement.IsSprinting)
        {
            SetState(
                StealthState.Running,
                runningVisibility
            );
        }
        else if (playerMovement.IsMoving)
        {
            SetState(
                StealthState.Walking,
                walkingVisibility
            );
        }
        else
        {
            SetState(
                StealthState.Idle,
                idleVisibility
            );
        }
    }

    private void SetState(
        StealthState newState,
        float visibility)
    {
        currentState = newState;
        CurrentVisibility = visibility;
    }
}

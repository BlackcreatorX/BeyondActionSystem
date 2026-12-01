
using UnityEngine;

public class GuardAI : MonoBehaviour
{
   public enum GuardState
{
    Patrol,
    Idle,
    Suspicious,
    Alerted,
    LostTarget
}

    [Header("References")]
    [SerializeField] private GuardVision guardVision;
    [SerializeField] private GuardPatrol guardPatrol;
    [SerializeField] private Transform player;
    [SerializeField] private GuardMovement guardMovement;

    [Header("Detection Settings")]
    [SerializeField] private float suspicionTime = 2f;
    [SerializeField] private float lostTargetTime = 5f;

    [Header("Debug")]
    [SerializeField] private GuardState currentState;

    private Vector3 lastKnownPosition;

    private float stateTimer;

    public GuardState CurrentState => currentState;

   private void Start()
{
    guardPatrol.StartPatrol();
}

    private void Update()
    {
        UpdateState();
    }

    private void UpdateState()
    {
        switch (CurrentState)
        {
            case GuardState.Patrol:
                HandlePatrol();
                break;
            case GuardState.Idle:
                HandleIdle();
                break;
            case GuardState.Suspicious:
                HandleSuspicious();
                break;
            case GuardState.Alerted:
                HandleAlerted();
                break;
            case GuardState.LostTarget:
                HandleLostTarget();
                break;
        }
    }

   private void HandleIdle()
{
    if (guardVision.CanSeePlayer)
    {
        guardMovement.StopMovement();
        ChangeState(GuardState.Suspicious);
    }
}

    private void HandleSuspicious()
    {
        if (!guardVision.CanSeePlayer)
        {
            ChangeState(GuardState.Idle);
            return;
        }

        stateTimer += Time.deltaTime;

        if (stateTimer >= suspicionTime)
        {
            ChangeState(GuardState.Alerted);
        }
    }

   private void HandleAlerted()
{
    lastKnownPosition = player.position;

    guardMovement.MoveTo(lastKnownPosition);

    if (!guardVision.CanSeePlayer)
    {
        ChangeState(GuardState.LostTarget);
    }
}

    private void HandleLostTarget()
{
    guardMovement.MoveTo(lastKnownPosition);

    if (guardMovement.HasReachedDestination)
    {
        stateTimer += Time.deltaTime;

      if (stateTimer >= lostTargetTime)
{
        ChangeState(GuardState.Patrol);
}
    }

    if (guardVision.CanSeePlayer)
    {
        ChangeState(GuardState.Alerted);
    }
}
private void ChangeState(GuardState newState)
{
    currentState = newState;
    stateTimer = 0f;

  if (newState == GuardState.Idle)
{
    guardMovement.StopMovement();
}

if (newState == GuardState.Patrol)
{
    guardPatrol.StartPatrol();
}

    Debug.Log($"{gameObject.name}: {currentState}");
}
private void HandlePatrol()
{
    if (guardVision.CanSeePlayer)
    {
        ChangeState(GuardState.Suspicious);
    }
}
}


using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GuardAI guardAI;

    [Header("Movement Settings")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float alertSpeed = 4f;

    private NavMeshAgent agent;
    private Animator animator;
    private bool hasRunningParameter;
    private static readonly int IsRunningParameter = Animator.StringToHash("IsRunning");
    public bool HasReachedDestination =>
    !agent.pathPending &&
    agent.remainingDistance <= agent.stoppingDistance;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.nameHash == IsRunningParameter && parameter.type == AnimatorControllerParameterType.Bool)
                {
                    hasRunningParameter = true;
                    break;
                }
            }
        }
    }

    private void Update()
    {
        UpdateMovement();
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (animator == null || !hasRunningParameter)
            return;

        bool isRunning = !agent.isStopped && agent.velocity.sqrMagnitude > 0.04f;
        animator.SetBool(IsRunningParameter, isRunning);
    }

    
private void UpdateMovement()
{
    switch (guardAI.CurrentState)
    {
        case GuardAI.GuardState.Patrol:
            agent.speed = patrolSpeed;
            agent.isStopped = false;
            break;

        case GuardAI.GuardState.Idle:
        case GuardAI.GuardState.Suspicious:
            agent.isStopped = true;
            break;

        case GuardAI.GuardState.Alerted:
            agent.speed = alertSpeed;
            agent.isStopped = false;
            break;

        case GuardAI.GuardState.LostTarget:
            agent.speed = patrolSpeed;
            agent.isStopped = false;
            break;
    }
}


    public void MoveTo(Vector3 destination)
    {
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void StopMovement()
    {
        agent.isStopped = true;
    }
}

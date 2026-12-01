
using UnityEngine;

public class GuardPatrol : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GuardMovement guardMovement;

    [Header("Patrol Route")]
    [SerializeField] private Transform[] waypoints;

    [Header("Settings")]
    [SerializeField] private float waitTime = 2f;

    private int currentWaypoint;
    private float waitTimer;
    private bool waiting;

    private void Update()
    {
        if (waypoints.Length == 0)
            return;

        if (waiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                waiting = false;
                MoveToNextWaypoint();
            }

            return;
        }

        if (guardMovement.HasReachedDestination)
        {
            waiting = true;
            waitTimer = 0f;
        }
    }

    public void StartPatrol()
    {
        waiting = false;
        MoveToNextWaypoint();
    }

    private void MoveToNextWaypoint()
    {
        currentWaypoint =
            (currentWaypoint + 1) % waypoints.Length;

        guardMovement.MoveTo(
            waypoints[currentWaypoint].position
        );
    }
}

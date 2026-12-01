
using UnityEngine;

public class GuardVision : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private StealthController playerStealth;

    [Header("Vision Settings")]
    [SerializeField] private float viewDistance = 10f;
    [SerializeField] private float viewAngle = 90f;

    [Header("Detection")]
    [SerializeField] private LayerMask obstacleMask;

    public bool CanSeePlayer { get; private set; }

    private void Update()
    {
        CheckPlayerVisibility();
        Debug.Log("Guard sees player: " + CanSeePlayer);
    }

    private void CheckPlayerVisibility()
    {
        CanSeePlayer = false;

        if (player == null)
            return;

        Vector3 directionToPlayer = player.position - transform.position;
        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer > viewDistance)
            return;

        float angleToPlayer = Vector3.Angle(
            transform.forward,
            directionToPlayer
        );

        if (angleToPlayer > viewAngle / 2f)
            return;

        if (Physics.Raycast(
            transform.position,
            directionToPlayer.normalized,
            distanceToPlayer,
            obstacleMask))
            return;

        CanSeePlayer = true;
    }
    private void OnDrawGizmos()
{
    Gizmos.color = CanSeePlayer ? Color.green : Color.red;

    Gizmos.DrawRay(
        transform.position,
        transform.forward * viewDistance
    );

    if (player != null)
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, player.position);
    }
}
}

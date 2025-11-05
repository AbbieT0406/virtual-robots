using UnityEngine;

public class RobotMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float rotationSpeed = 90f;
    public float stoppingDistance = 0.1f;

    private Vector3 targetPosition;
    private bool hasTarget = false;
    private bool isMovingToTarget = false;

    // Public method to set target from other scripts
    public void MoveToPoint(Vector3 point)
    {
        targetPosition = point;
        targetPosition.y = transform.position.y; // Keep current height
        hasTarget = true;
        isMovingToTarget = true;

        Debug.Log($"Robot moving to: {targetPosition}");
    }

    // Public method to stop movement
    public void StopMovement()
    {
        hasTarget = false;
        isMovingToTarget = false;
    }

    void Update()
    {
        if (hasTarget)
        {
            MoveToTarget();
        }
    }

    void MoveToTarget()
    {
        // Move towards target
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        // Rotate to face movement direction
        Vector3 moveDirection = (targetPosition - transform.position).normalized;
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Check if reached target
        if (Vector3.Distance(transform.position, targetPosition) <= stoppingDistance)
        {
            hasTarget = false;
            isMovingToTarget = false;
            Debug.Log("Robot reached target");
        }
    }

    public bool IsMovingToTarget()
    {
        return isMovingToTarget;
    }
}
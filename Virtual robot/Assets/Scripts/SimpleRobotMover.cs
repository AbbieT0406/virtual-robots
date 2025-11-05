using UnityEngine;

public class SimpleRobotMover : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed = 2.0f;
    [SerializeField] private float rotationSpeed = 90.0f;
    [SerializeField] private float stoppingDistance = 0.1f;

    [Header("VR Reference")]
    [SerializeField] private PlaneCoordinateGetter coordinateGetter;

    private Vector3 targetPosition;
    private bool hasTarget = false;

    void Update()
    {
        // Check if we have coordinates from the VR pointer
        if (coordinateGetter != null)
        {
            Vector3 currentCoords = coordinateGetter.GetCurrentHitPoint();

            // If coordinates are valid (not zero) and we're not already moving to that target
            if (currentCoords != Vector3.zero && !hasTarget)
            {
                SetTarget(currentCoords);
            }
        }

        // Move robot if we have a target
        if (hasTarget)
        {
            MoveToTarget();
        }
    }

    private void SetTarget(Vector3 newTarget)
    {
        targetPosition = newTarget;
        hasTarget = true;
        Debug.Log($"Robot target set to: {targetPosition}");
    }

    private void MoveToTarget()
    {
        // Calculate direction to target
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0; // Keep movement horizontal

        float distanceToTarget = direction.magnitude;

        // Stop if reached target
        if (distanceToTarget <= stoppingDistance)
        {
            hasTarget = false;
            Debug.Log("Robot arrived at target!");
            return;
        }

        // Rotate towards target
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Move forward
        transform.position += transform.forward * movementSpeed * Time.deltaTime;
    }
}

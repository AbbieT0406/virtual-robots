using UnityEngine;
using UnityEngine.XR.Hands;

public class HandPointingController : MonoBehaviour
{
    [Header("Hand Pointing Settings")]
    public float raycastDistance = 10f;
    public LayerMask targetLayers = -1; // All layers by default

    [Header("Visual Feedback")]
    public LineRenderer pointerLine;
    public GameObject targetMarker;

    private XRHandTrackingEvents handEvents;
    private RobotMovement targetRobot;
    private bool isPointing = false;

    void Start()
    {
        handEvents = GetComponent<XRHandTrackingEvents>();

        // Find the robot in the scene
        targetRobot = FindObjectOfType<RobotMovement>();

        // Create visual elements if not assigned
        if (pointerLine == null)
            CreatePointerLine();

        if (targetMarker == null)
            CreateTargetMarker();

        Debug.Log($"Hand pointing controller ready on {gameObject.name}");
    }

    void CreatePointerLine()
    {
        GameObject lineObj = new GameObject("PointerLine");
        pointerLine = lineObj.AddComponent<LineRenderer>();
        pointerLine.positionCount = 2;
        pointerLine.startWidth = 0.01f;
        pointerLine.endWidth = 0.005f;
        pointerLine.material = new Material(Shader.Find("Sprites/Default"));
        pointerLine.startColor = Color.green;
        pointerLine.endColor = Color.red;
        pointerLine.enabled = false;
    }

    void CreateTargetMarker()
    {
        GameObject markerObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        markerObj.name = "TargetMarker";
        markerObj.transform.localScale = Vector3.one * 0.1f;
        markerObj.GetComponent<Renderer>().material.color = Color.yellow;
        targetMarker = markerObj;
        targetMarker.SetActive(false);

        // Remove the collider so it doesn't interfere with raycasts
        Destroy(markerObj.GetComponent<Collider>());
    }

    void Update()
    {
        // Check for pointing gesture (you can customize this)
        bool shouldPoint = CheckPointingGesture();

        if (shouldPoint && !isPointing)
        {
            StartPointing();
        }
        else if (!shouldPoint && isPointing)
        {
            StopPointing();
        }

        if (isPointing)
        {
            UpdatePointer();

            // Send robot to target when gesture is confirmed
            if (ShouldSendRobot())
            {
                SendRobotToTarget();
            }
        }
    }

    bool CheckPointingGesture()
    {
        // Simple pointing gesture - index finger extended
        // For now, just use a key press for testing
        // In real implementation, use hand tracking data

        // Test with space key - replace with actual hand tracking
        return Input.GetKey(KeyCode.Space);

        // For real hand tracking, you would check finger positions here
        // Example: return IsIndexFingerExtended() && AreOtherFingersCurled();
    }

    bool ShouldSendRobot()
    {
        // Send robot when user confirms (e.g., pinch, button press, etc.)
        // Test with mouse click - replace with hand tracking gesture
        return Input.GetMouseButtonDown(0);

        // For hand tracking: return IsPinching() || IsThumbUp();
    }

    void StartPointing()
    {
        isPointing = true;
        pointerLine.enabled = true;
        targetMarker.SetActive(true);
        Debug.Log("Started pointing");
    }

    void StopPointing()
    {
        isPointing = false;
        pointerLine.enabled = false;
        targetMarker.SetActive(false);
        Debug.Log("Stopped pointing");
    }

    void UpdatePointer()
    {
        Vector3 handPosition = transform.position;
        Vector3 pointerDirection = transform.forward;

        // Update pointer line
        pointerLine.SetPosition(0, handPosition);
        pointerLine.SetPosition(1, handPosition + pointerDirection * raycastDistance);

        // Check for target surface
        RaycastHit hit;
        if (Physics.Raycast(handPosition, pointerDirection, out hit, raycastDistance, targetLayers))
        {
            // Show target marker at hit point
            targetMarker.transform.position = hit.point + Vector3.up * 0.01f;
            targetMarker.SetActive(true);
        }
        else
        {
            targetMarker.SetActive(false);
        }
    }

    void SendRobotToTarget()
    {
        if (targetRobot == null) return;

        Vector3 handPosition = transform.position;
        Vector3 pointerDirection = transform.forward;

        RaycastHit hit;
        if (Physics.Raycast(handPosition, pointerDirection, out hit, raycastDistance, targetLayers))
        {
            // Tell the robot to move to this point
            targetRobot.MoveToPoint(hit.point);
            Debug.Log($"Sent robot to: {hit.point}");
        }
    }

    // Public method to manually set target (for other scripts)
    public void SetRobotTarget(Vector3 position)
    {
        if (targetRobot != null)
        {
            targetRobot.MoveToPoint(position);
        }
    }
}
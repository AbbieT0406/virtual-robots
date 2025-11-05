using UnityEngine;
using UnityEngine.XR;

public class SimpleHandPinchControl : MonoBehaviour
{
    [Header("Hand Setup")]
    public XRNode handNode = XRNode.RightHand;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float stoppingDistance = 0.5f;

    private Vector3 targetPosition;
    private bool hasTarget = false;
    private RobotMovement squareMovement;
    private InputDevice handDevice;
    private LineRenderer pointerLine;

    void Start()
    {
        squareMovement = GetComponent<RobotMovement>();
        handDevice = InputDevices.GetDeviceAtXRNode(handNode);
        CreatePointerLine();
    }

    void CreatePointerLine()
    {
        GameObject lineObj = new GameObject("PinchPointer");
        pointerLine = lineObj.AddComponent<LineRenderer>();
        pointerLine.positionCount = 2;
        pointerLine.startWidth = 0.01f;
        pointerLine.endWidth = 0.01f;
        pointerLine.material = new Material(Shader.Find("Sprites/Default"));
        pointerLine.startColor = Color.yellow;
        pointerLine.endColor = Color.red;
        pointerLine.enabled = false;
    }

    void Update()
    {
        if (!handDevice.isValid)
            handDevice = InputDevices.GetDeviceAtXRNode(handNode);

        CheckPinchGesture();
        MoveToTarget();
    }

    void CheckPinchGesture()
    {
        // Use index finger pinch (trigger) and show pointer when ready to point
        if (handDevice.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerPressed))
        {
            if (triggerPressed)
            {
                ShowPinchPointer();
            }
            else
            {
                pointerLine.enabled = false;
            }
        }

        // Use grip to confirm target (pinch gesture)
        if (handDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool gripPressed) && gripPressed)
        {
            SetTargetFromPinch();
        }
    }

    void ShowPinchPointer()
    {
        Vector3 handPosition;
        Quaternion handRotation;

        if (handDevice.TryGetFeatureValue(CommonUsages.devicePosition, out handPosition) &&
            handDevice.TryGetFeatureValue(CommonUsages.deviceRotation, out handRotation))
        {
            pointerLine.enabled = true;
            Vector3 pointerDir = handRotation * Vector3.forward;

            pointerLine.SetPosition(0, handPosition);
            pointerLine.SetPosition(1, handPosition + pointerDir * 4f);
        }
    }

    void SetTargetFromPinch()
    {
        Vector3 handPosition;
        Quaternion handRotation;

        if (handDevice.TryGetFeatureValue(CommonUsages.devicePosition, out handPosition) &&
            handDevice.TryGetFeatureValue(CommonUsages.deviceRotation, out handRotation))
        {
            Vector3 pointerDir = handRotation * Vector3.forward;
            RaycastHit hit;

            Debug.DrawRay(handPosition, pointerDir * 10f, Color.white, 2f);

            if (Physics.Raycast(handPosition, pointerDir, out hit, 10f))
            {
                Debug.Log($"Hit: {hit.collider.name} at position {hit.point}");
                targetPosition = hit.point;
                targetPosition.y = transform.position.y;
                hasTarget = true;

                if (squareMovement != null)
                    squareMovement.enabled = false;

                Debug.Log($"Target set from hand pinch: {targetPosition}");
            }
            else
            {
                Debug.LogWarning("Raycast didn't hit anything! Check floor collider.");
            }
        }
    }

    void MoveToTarget()
    {
        if (!hasTarget) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) <= stoppingDistance)
        {
            hasTarget = false;
            if (squareMovement != null)
                squareMovement.enabled = true;
        }
    }
}

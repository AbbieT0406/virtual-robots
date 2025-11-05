using UnityEngine;
using UnityEngine.XR.Hands;

public class SimpleHandPoint : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float stoppingDistance = 0.5f;

    private Vector3 targetPosition;
    private bool hasTarget = false;
    private RobotMovement squareMovement;
    private LineRenderer pointerLine;
    private XRHandTrackingEvents handToUse;

    void Start()
    {
        squareMovement = GetComponent<RobotMovement>();
        CreatePointerLine();
        FindAnyHand();

        Debug.Log("Simple Hand Point - Robot follows your hand pointer");
    }

    void FindAnyHand()
    {
        // Just find the first available hand
        handToUse = FindObjectOfType<XRHandTrackingEvents>();

        if (handToUse != null)
        {
            Debug.Log("Using hand: " + handToUse.gameObject.name);
        }
        else
        {
            Debug.LogError("No XRHandTrackingEvents found in scene!");
        }
    }

    void CreatePointerLine()
    {
        GameObject lineObj = new GameObject("HandPointer");
        pointerLine = lineObj.AddComponent<LineRenderer>();
        pointerLine.positionCount = 2;
        pointerLine.startWidth = 0.01f;
        pointerLine.endWidth = 0.005f;
        pointerLine.material = new Material(Shader.Find("Sprites/Default"));
        pointerLine.startColor = Color.yellow;
        pointerLine.endColor = Color.red;
        pointerLine.enabled = false;
    }

    void Update()
    {
        if (handToUse != null)
        {
            UpdateHandPointer();
        }

        MoveToTarget();
    }

    void UpdateHandPointer()
    {
        Transform handTransform = handToUse.transform;

        // Always show pointer
        pointerLine.enabled = true;

        Vector3 pointerDir = handTransform.forward;
        Vector3 pointerStart = handTransform.position + handTransform.forward * 0.1f;

        pointerLine.SetPosition(0, pointerStart);
        pointerLine.SetPosition(1, pointerStart + pointerDir * 4f);

        // Set target continuously
        RaycastHit hit;
        if (Physics.Raycast(pointerStart, pointerDir, out hit, 10f))
        {
            targetPosition = hit.point;
            targetPosition.y = transform.position.y;
            hasTarget = true;

            if (squareMovement != null)
                squareMovement.enabled = false;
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
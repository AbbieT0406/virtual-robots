using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class RobotUIPointToMove : MonoBehaviour
{
    [Header("XR Controller")]
    public XRNode controllerNode = XRNode.RightHand;

    [Header("UI Setup")]
    public XRRayInteractor rayInteractor;
    public LayerMask uiLayerMask;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;

    private Vector3 targetPosition;
    private bool hasTarget = false;
    private RobotMovement squareMovement;
    private InputDevice controller;

    void Start()
    {
        squareMovement = GetComponent<RobotMovement>();
        controller = InputDevices.GetDeviceAtXRNode(controllerNode);

        if (rayInteractor != null)
        {
            rayInteractor.enabled = false;
        }
    }

    void Update()
    {
        // Toggle UI pointer with primary button
        if (controller.TryGetFeatureValue(CommonUsages.primaryButton, out bool thumbstickPressed) && thumbstickPressed)
        {
            if (rayInteractor != null && !rayInteractor.enabled)
            {
                rayInteractor.enabled = true;
                if (squareMovement != null)
                    squareMovement.enabled = false;
            }

            CheckForUIClick();
        }
        else
        {
            if (rayInteractor != null && rayInteractor.enabled)
            {
                rayInteractor.enabled = false;
            }
        }

        MoveToTarget();
    }

    void CheckForUIClick()
    {
        if (rayInteractor == null) return;

        // Check if ray interactor is hitting UI
        if (rayInteractor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
        {
            // Check if it's a ground point or UI button
            if (hit.collider.CompareTag("Ground") || hit.collider.CompareTag("MoveTarget"))
            {
                targetPosition = hit.point;
                hasTarget = true;
            }
        }
    }

    void MoveToTarget()
    {
        if (!hasTarget) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            hasTarget = false;
            if (squareMovement != null)
                squareMovement.enabled = true;
        }
    }
}

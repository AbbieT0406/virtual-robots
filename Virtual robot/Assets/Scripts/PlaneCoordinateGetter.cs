using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class PlaneCoordinateGetter : MonoBehaviour
{
    [SerializeField] private XRRayInteractor rayInteractor;
    [SerializeField] private LayerMask planeLayerMask;
    [SerializeField] private Transform visualIndicator;

    private Vector3 lastHitPoint;
    private bool isHittingPlane;
    private InputDevice rightController;

    void Start()
    {
        rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    void Update()
    {
        if (rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerPressed))
        {
            Debug.Log($"Trigger pressed: {triggerPressed}");

            if (triggerPressed)
            {
                CheckRaycastHit();
            }
            else
            {
                if (visualIndicator != null)
                    visualIndicator.gameObject.SetActive(false);
                isHittingPlane = false;
            }
        }
    }

    private void CheckTriggerAndRaycast()
    {
        // Check if trigger is squeezed
        if (rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerPressed) && triggerPressed)
        {
            CheckRaycastHit();
        }
        else
        {
            // Hide visual indicator when not squeezing
            if (visualIndicator != null)
                visualIndicator.gameObject.SetActive(false);

            isHittingPlane = false;
        }
    }

    private void CheckRaycastHit()
    {
        RaycastHit hit;

        if (rayInteractor.TryGetCurrent3DRaycastHit(out hit))
        {
            Debug.Log($"Hit object: {hit.collider.gameObject.name}");
            Debug.Log($"Object layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)}");

            if (((1 << hit.collider.gameObject.layer) & planeLayerMask) != 0)
            {
                lastHitPoint = hit.point;
                isHittingPlane = true;

                Debug.Log($"SUCCESS - Coordinates: {lastHitPoint}");

                if (visualIndicator != null)
                {
                    visualIndicator.position = lastHitPoint;
                    visualIndicator.gameObject.SetActive(true);
                }
            }
            else
            {
                Debug.Log($" Wrong layer - expected plane layer");
            }
        }
        else
        {
            Debug.Log(" No raycast hit detected");
            isHittingPlane = false;
            if (visualIndicator != null)
                visualIndicator.gameObject.SetActive(false);
        }
    }


    public Vector3 GetCurrentHitPoint()
    {
        return isHittingPlane ? lastHitPoint : Vector3.zero;
    }
}
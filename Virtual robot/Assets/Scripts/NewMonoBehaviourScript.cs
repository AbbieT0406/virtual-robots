using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RobotPickup : MonoBehaviour
{
    void Start()
    {
        // Add required components
        XRGrabInteractable grabInteractable = gameObject.AddComponent<XRGrabInteractable>();
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        // Configure grab settings
        grabInteractable.movementType = XRBaseInteractable.MovementType.Instantaneous;
        grabInteractable.throwOnDetach = false;
        grabInteractable.attachEaseInTime = 0.1f;

        // Configure rigidbody
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Add collider if not present
        if (GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            // Adjust collider size based on your sprite
            collider.size = new Vector3(1f, 1f, 0.1f);
        }
    }
}

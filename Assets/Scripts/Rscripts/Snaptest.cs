using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SnapBackToBack : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    
    [Header("Back Target")]
    public Transform backSocketTransform; 

    void Awake()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        grabInteractable.selectExited.AddListener(OnReleased);
        grabInteractable.selectEntered.AddListener(OnGrabbed);
    }

    void OnDisable()
    {
        grabInteractable.selectExited.RemoveListener(OnReleased);
        grabInteractable.selectEntered.RemoveListener(OnGrabbed);
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (backSocketTransform != null)
        {
            // Parent to the back so it moves with the player's body
            transform.SetParent(backSocketTransform);

            // Snap local position and rotation to zero relative to the back socket
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            // Lock physics so gravity doesn't pull it down
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        // Unparent when grabbed so it can follow the hand freely
        transform.SetParent(null);

        // Re-enable physics
        rb.isKinematic = false;
        rb.useGravity = true;
    }
}
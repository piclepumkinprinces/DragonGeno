using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SimpleSnapBack : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private BoxCollider boxCollider;

    [Header("Assign Your Transforms Here")]
    public Transform handHandleTransform;
    public Transform backSocketTransform;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();

        transform.SetParent(backSocketTransform);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        rb.isKinematic = true;
        rb.useGravity = false;

        if (boxCollider != null) boxCollider.enabled = true;
    }

    void Update()
    {
        bool isBeingHeld = grabInteractable.isSelected;

        if (!isBeingHeld)
        {
            transform.SetParent(backSocketTransform);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            rb.isKinematic = true;
            rb.useGravity = false;

            if (boxCollider != null) boxCollider.enabled = true;
        }
        else
        {
            transform.SetParent(handHandleTransform);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            rb.isKinematic = true;
            rb.useGravity = false;

            if (boxCollider != null) boxCollider.enabled = false;
        }
    }
}
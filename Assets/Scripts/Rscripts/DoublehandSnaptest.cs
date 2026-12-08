using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class DoublehandSnaptest : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private BoxCollider boxCollider;
    private SnapOffset snapOffset;

    [Header("Handles")]
    public Transform rightHandHandleTransform;
    public Transform leftHandHandleTransform;
    public Transform backSocketTransform;
    public bool inRighthand, inLefthand;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
        snapOffset = GetComponent<SnapOffset>();

        ApplySnap(
            backSocketTransform,
            snapOffset != null ? snapOffset.backSocketPositionOffset : Vector3.zero,
            snapOffset != null ? snapOffset.backSocketRotationOffset : Vector3.zero
        );

        rb.isKinematic = true;
        rb.useGravity = false;

        if (boxCollider != null) boxCollider.enabled = true;
    }

    void Update()
    {
        bool isBeingHeld = grabInteractable.isSelected;

        if (!isBeingHeld)
        {
            inRighthand = false;
            inLefthand = false;

            ApplySnap(
                backSocketTransform,
                snapOffset != null ? snapOffset.backSocketPositionOffset : Vector3.zero,
                snapOffset != null ? snapOffset.backSocketRotationOffset : Vector3.zero
            );

            rb.isKinematic = true;
            rb.useGravity = false;

            if (boxCollider != null) boxCollider.enabled = true;
        }
        else
        {
            UpdateHandBools();
            Transform targetHandle = GetActiveHandHandle();

            Vector3 posOffset = Vector3.zero;
            Vector3 rotOffset = Vector3.zero;

            if (snapOffset != null)
            {
                if (inLefthand)
                {
                    posOffset = snapOffset.leftHandPositionOffset;
                    rotOffset = snapOffset.leftHandRotationOffset;
                }
                else
                {
                    posOffset = snapOffset.rightHandPositionOffset;
                    rotOffset = snapOffset.rightHandRotationOffset;
                }
            }

            ApplySnap(targetHandle, posOffset, rotOffset);

            rb.isKinematic = true;
            rb.useGravity = false;

            if (boxCollider != null) boxCollider.enabled = false;
        }
    }

    private void ApplySnap(Transform targetParent, Vector3 posOffset, Vector3 rotOffset)
    {
        transform.SetParent(targetParent);
        transform.localPosition = posOffset;
        transform.localRotation = Quaternion.Euler(rotOffset);
    }

    private void UpdateHandBools()
    {
        inRighthand = false;
        inLefthand = false;

        foreach (IXRSelectInteractor interactor in grabInteractable.interactorsSelecting)
        {
            string interactorName = interactor.transform.name.ToLower();
            string parentName = interactor.transform.parent != null
                ? interactor.transform.parent.name.ToLower()
                : "";

            if (interactorName.Contains("left") || parentName.Contains("left"))
            {
                inLefthand = true;
                return;
            }

            if (interactorName.Contains("right") || parentName.Contains("right"))
            {
                inRighthand = true;
                return;
            }
        }

        if (rightHandHandleTransform != null)
            inRighthand = true;
        else if (leftHandHandleTransform != null)
            inLefthand = true;
    }

    private Transform GetActiveHandHandle()
    {
        if (inLefthand && leftHandHandleTransform != null)
            return leftHandHandleTransform;

        if (inRighthand && rightHandHandleTransform != null)
            return rightHandHandleTransform;

        return rightHandHandleTransform != null ? rightHandHandleTransform : leftHandHandleTransform;
    }
}
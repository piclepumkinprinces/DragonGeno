using System.Collections.Generic;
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
    public Transform secondHandHandleTransform;
    public Transform backSocketTransform;

    [Header("Hand State")]
    public bool inRighthand;
    public bool inLefthand;
    public bool isTwoHanded;

    private Transform primaryHandHandle;
    private Transform secondaryHandTarget;
    private Vector3 originalSecondaryLocalPos;
    private Quaternion originalSecondaryLocalRot;
    private bool hasSavedSecondaryPose;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
        snapOffset = GetComponent<SnapOffset>();

        // Ensure multiple interactors can select the gun if using XRI multi-select
        if (grabInteractable != null)
        {
            grabInteractable.selectMode = InteractableSelectMode.Multiple;
        }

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
            RestoreSecondaryHand();
            inRighthand = false;
            inLefthand = false;
            isTwoHanded = false;
            primaryHandHandle = null;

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
            UpdateHandStates();

            Vector3 posOffset = Vector3.zero;
            Vector3 rotOffset = Vector3.zero;

            if (snapOffset != null && primaryHandHandle != null)
            {
                if (primaryHandHandle == leftHandHandleTransform)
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

            if (primaryHandHandle != null)
            {
                ApplySnap(primaryHandHandle, posOffset, rotOffset);
            }

            if (isTwoHanded)
            {
                SnapSecondaryHandToHandle();
            }
            else
            {
                RestoreSecondaryHand();
            }

            rb.isKinematic = true;
            rb.useGravity = false;

            if (boxCollider != null) boxCollider.enabled = false;
        }
    }

    private void ApplySnap(Transform targetParent, Vector3 posOffset, Vector3 rotOffset)
    {
        if (targetParent == null) return;

        transform.SetParent(targetParent);
        transform.localPosition = posOffset;
        transform.localRotation = Quaternion.Euler(rotOffset);
    }

    private void UpdateHandStates()
    {
        inRighthand = false;
        inLefthand = false;

        IReadOnlyList<IXRSelectInteractor> selecting = grabInteractable.interactorsSelecting;

        foreach (IXRSelectInteractor interactor in selecting)
        {
            if (IsLeftInteractor(interactor))
                inLefthand = true;
            else if (IsRightInteractor(interactor))
                inRighthand = true;
        }

        isTwoHanded = inRighthand && inLefthand && selecting.Count >= 2;

        // First interactor in list is treated as the primary hand
        if (selecting.Count > 0)
        {
            if (IsLeftInteractor(selecting[0]))
                primaryHandHandle = leftHandHandleTransform != null ? leftHandHandleTransform : rightHandHandleTransform;
            else if (IsRightInteractor(selecting[0]))
                primaryHandHandle = rightHandHandleTransform != null ? rightHandHandleTransform : leftHandHandleTransform;
            else
                primaryHandHandle = rightHandHandleTransform != null ? rightHandHandleTransform : leftHandHandleTransform;
        }
    }

    private void SnapSecondaryHandToHandle()
    {
        if (secondHandHandleTransform == null) return;

        IReadOnlyList<IXRSelectInteractor> selecting = grabInteractable.interactorsSelecting;
        if (selecting.Count < 2) return;

        IXRSelectInteractor secondInteractor = selecting[1];
        Transform targetToMove = GetHandVisualOrAttachTransform(secondInteractor);
        if (targetToMove == null) return;

        if (secondaryHandTarget != targetToMove)
        {
            RestoreSecondaryHand();
            secondaryHandTarget = targetToMove;
            originalSecondaryLocalPos = secondaryHandTarget.localPosition;
            originalSecondaryLocalRot = secondaryHandTarget.localRotation;
            hasSavedSecondaryPose = true;
        }

        secondaryHandTarget.position = secondHandHandleTransform.position;
        secondaryHandTarget.rotation = secondHandHandleTransform.rotation;
    }

    private void RestoreSecondaryHand()
    {
        if (hasSavedSecondaryPose && secondaryHandTarget != null)
        {
            secondaryHandTarget.localPosition = originalSecondaryLocalPos;
            secondaryHandTarget.localRotation = originalSecondaryLocalRot;
        }

        secondaryHandTarget = null;
        hasSavedSecondaryPose = false;
    }

    private Transform GetHandVisualOrAttachTransform(IXRSelectInteractor interactor)
    {
        if (interactor == null) return null;

        // Prefer child hand mesh / model if present under controller/interactor, otherwise attach/interactor transform
        foreach (Transform child in interactor.transform)
        {
            string childName = child.name.ToLower();
            if (childName.Contains("hand") || childName.Contains("model") || childName.Contains("mesh"))
            {
                return child;
            }
        }

        if (interactor.transform.parent != null)
        {
            foreach (Transform sibling in interactor.transform.parent)
            {
                string siblingName = sibling.name.ToLower();
                if (siblingName.Contains("hand") || siblingName.Contains("model") || siblingName.Contains("mesh"))
                {
                    return sibling;
                }
            }
        }

        return interactor.transform;
    }

    private bool IsLeftInteractor(IXRSelectInteractor interactor)
    {
        string interactorName = interactor.transform.name.ToLower();
        string parentName = interactor.transform.parent != null
            ? interactor.transform.parent.name.ToLower()
            : "";
        return interactorName.Contains("left") || parentName.Contains("left");
    }

    private bool IsRightInteractor(IXRSelectInteractor interactor)
    {
        string interactorName = interactor.transform.name.ToLower();
        string parentName = interactor.transform.parent != null
            ? interactor.transform.parent.name.ToLower()
            : "";
        return interactorName.Contains("right") || parentName.Contains("right");
    }
}
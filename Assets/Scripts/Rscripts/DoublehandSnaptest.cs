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

    [Header("Single-Hand & Back Handles")]
    public Transform rightHandHandleTransform;
    public Transform leftHandHandleTransform;
    public Transform backSocketTransform;

    [Header("Two-Hand Crossbow Handles")]
    public Transform handle1; // First hand grip on crossbow
    public Transform handle2; // Second hand / foregrip on crossbow

    [Header("Two-Hand Blend (0 = handle1, 0.5 = exact middle, 1 = handle2)")]
    [Range(0f, 1f)]
    public float twoHandMidpointBlend = 0.5f;

    [Header("Hand State")]
    public bool inRighthand;
    public bool inLefthand;
    public bool isTwoHanded;

    private Transform primaryHandHandle;
    private Transform firstHandInteractorTransform;
    private Transform secondHandInteractorTransform;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
        snapOffset = GetComponent<SnapOffset>();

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

    void LateUpdate()
    {
        bool isBeingHeld = grabInteractable.isSelected;

        if (!isBeingHeld)
        {
            inRighthand = false;
            inLefthand = false;
            isTwoHanded = false;
            primaryHandHandle = null;
            firstHandInteractorTransform = null;
            secondHandInteractorTransform = null;

            ApplySnap(
                backSocketTransform,
                snapOffset != null ? snapOffset.backSocketPositionOffset : Vector3.zero,
                snapOffset != null ? snapOffset.backSocketRotationOffset : Vector3.zero
            );

            rb.isKinematic = true;
            rb.useGravity = false;

            if (boxCollider != null) boxCollider.enabled = true;
            return;
        }

        UpdateHandStates();

        if (isTwoHanded && handle1 != null && handle2 != null &&
            firstHandInteractorTransform != null && secondHandInteractorTransform != null)
        {
            ApplyTwoHandMidpointAndAim();
        }
        else if (primaryHandHandle != null)
        {
            Vector3 posOffset = Vector3.zero;
            Vector3 rotOffset = Vector3.zero;

            if (snapOffset != null)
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

            ApplySnap(primaryHandHandle, posOffset, rotOffset);
        }

        rb.isKinematic = true;
        rb.useGravity = false;

        // Keep collider enabled so the second hand can always select the crossbow
        if (boxCollider != null) boxCollider.enabled = true;
    }

    private void ApplyTwoHandMidpointAndAim()
    {
        // Unparent while positioning in world space from both hands
        transform.SetParent(null);

        Vector3 handPos1 = firstHandInteractorTransform.position;
        Vector3 handPos2 = secondHandInteractorTransform.position;

        // Desired world position between the two hands
        Vector3 desiredPivotWorldPos = Vector3.Lerp(handPos1, handPos2, twoHandMidpointBlend);

        // Direction from hand 1 to hand 2 gives the two-handed aim line
        Vector3 aimDir = handPos2 - handPos1;
        if (aimDir.sqrMagnitude < 0.0001f)
        {
            aimDir = firstHandInteractorTransform.forward;
        }
        aimDir.Normalize();

        // Vector from handle1 to handle2 in the crossbow's local space
        Vector3 localHandleDelta = handle2.localPosition - handle1.localPosition;
        if (localHandleDelta.sqrMagnitude < 0.0001f)
        {
            localHandleDelta = Vector3.forward;
        }

        // Rotate crossbow so its handle1->handle2 axis aligns with hand1->hand2
        Quaternion aimRotation = Quaternion.FromToRotation(localHandleDelta.normalized, aimDir);

        // Blend roll/twist with the primary hand so the crossbow doesn't spin unexpectedly
        Vector3 primaryUp = firstHandInteractorTransform.up;
        Quaternion twistAlign = Quaternion.LookRotation(aimDir, primaryUp);
        transform.rotation = Quaternion.Slerp(aimRotation, twistAlign, 0.35f);

        // Place the blended point between handle1 and handle2 at desiredPivotWorldPos
        Vector3 localBlendedHandlePos = Vector3.Lerp(handle1.localPosition, handle2.localPosition, twoHandMidpointBlend);
        Vector3 worldBlendedHandleOffset = transform.TransformVector(localBlendedHandlePos);
        transform.position = desiredPivotWorldPos - worldBlendedHandleOffset;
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
        firstHandInteractorTransform = null;
        secondHandInteractorTransform = null;

        IReadOnlyList<IXRSelectInteractor> selecting = grabInteractable.interactorsSelecting;

        foreach (IXRSelectInteractor interactor in selecting)
        {
            if (IsLeftInteractor(interactor))
                inLefthand = true;
            else if (IsRightInteractor(interactor))
                inRighthand = true;
        }

        if (selecting.Count >= 1)
        {
            firstHandInteractorTransform = selecting[0].transform;
        }

        if (selecting.Count >= 2)
        {
            secondHandInteractorTransform = selecting[1].transform;
        }

        isTwoHanded = selecting.Count >= 2;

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
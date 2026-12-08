using UnityEngine;

public class SnapOffset : MonoBehaviour
{
    [Header("Right Hand Offset")]
    public Vector3 rightHandPositionOffset = Vector3.zero;
    public Vector3 rightHandRotationOffset = Vector3.zero;

    [Header("Left Hand Offset")]
    public Vector3 leftHandPositionOffset = Vector3.zero;
    public Vector3 leftHandRotationOffset = Vector3.zero;

    [Header("Back Socket Offset")]
    public Vector3 backSocketPositionOffset = Vector3.zero;
    public Vector3 backSocketRotationOffset = Vector3.zero;
}
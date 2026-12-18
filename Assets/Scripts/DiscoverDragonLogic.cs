using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DiscoverDragonLogic : MonoBehaviour
{
    private XRGrabInteractable grab;

    public DragonIndex dragonIndex;

    public InputActionProperty leftTrigger;
    public InputActionProperty rightTrigger;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        grab.selectMode = InteractableSelectMode.Single;
    }

    void LateUpdate()
    {
        if (leftTrigger.action.WasPressedThisFrame() || rightTrigger.action.WasPressedThisFrame() || Input.GetKey(KeyCode.Space))
        {

        }
    }
}

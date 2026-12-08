using UnityEngine;

public class VentDoorInteractable : Interactable
{
    public enum DoorOpenType
    {
        Rotate,
        Slide
    }

    [Header("Vent Door Settings")]
    public DoorOpenType openType = DoorOpenType.Rotate;
    public Transform doorTransform;
    public Vector3 openRotationOffset = new Vector3(0f, 90f, 0f);
    public Vector3 openPositionOffset = new Vector3(0f, 1.5f, 0f);
    public float openSpeed = 4f;
    public bool isOpen = false;
    public bool oneTimeOpen = false;
    public bool disableColliderWhenOpen = false;

    private Quaternion closedRotation;
    private Quaternion targetOpenRotation;
    private Vector3 closedPosition;
    private Vector3 targetOpenPosition;
    private Collider doorCollider;

    private void Awake()
    {
        if (doorTransform == null)
            doorTransform = transform;

        closedRotation = doorTransform.localRotation;
        targetOpenRotation = closedRotation * Quaternion.Euler(openRotationOffset);

        closedPosition = doorTransform.localPosition;
        targetOpenPosition = closedPosition + openPositionOffset;

        doorCollider = doorTransform.GetComponent<Collider>();

        if (string.IsNullOrEmpty(interactionPrompt) || interactionPrompt == "Interact")
            interactionPrompt = isOpen ? "Close" : "Open";
    }

    private void Update()
    {
        if (openType == DoorOpenType.Rotate)
        {
            Quaternion target = isOpen ? targetOpenRotation : closedRotation;
            doorTransform.localRotation = Quaternion.Slerp(doorTransform.localRotation, target, openSpeed * Time.deltaTime);
        }
        else
        {
            Vector3 target = isOpen ? targetOpenPosition : closedPosition;
            doorTransform.localPosition = Vector3.Lerp(doorTransform.localPosition, target, openSpeed * Time.deltaTime);
        }
    }

    public override void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor))
            return;

        isOpen = !isOpen;
        interactionPrompt = isOpen ? "Close" : "Open";

        if (disableColliderWhenOpen && doorCollider != null)
        {
            doorCollider.enabled = !isOpen;
        }

        if (oneTimeOpen && isOpen)
        {
            canInteract = false;
        }

        base.Interact(interactor);
    }
}

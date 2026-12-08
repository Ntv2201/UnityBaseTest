using UnityEngine;

public class ButtonInteractable : Interactable
{
    [Header("Button Settings")]
    public bool oneTimeUse = false;
    public float cooldown = 0.5f;

    private float nextInteractTime;

    private void Awake()
    {
        if (string.IsNullOrEmpty(interactionPrompt) || interactionPrompt == "Interact")
            interactionPrompt = "Press";
    }

    public override bool CanInteract(GameObject interactor)
    {
        return base.CanInteract(interactor) && Time.time >= nextInteractTime;
    }

    public override void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor))
            return;
            
        base.Interact(interactor);

        nextInteractTime = Time.time + cooldown;

        if (oneTimeUse)
        {
            canInteract = false;
        }

    }
}

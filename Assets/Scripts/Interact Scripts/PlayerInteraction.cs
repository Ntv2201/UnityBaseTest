using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    public InteractionUI interactionUI;
    private AnimatorManager animatorManager;

    [Header("Current Target")]
    [SerializeField] private Interactable currentInteractable;

    private void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();

        if (interactionUI == null)
        {
            interactionUI = GetComponent<InteractionUI>();
        }

        if (interactionUI == null)
        {
            interactionUI = gameObject.AddComponent<InteractionUI>();
        }

        interactionUI.Initialize(TryInteract);
    }

    private void Update()
    {
        UpdateNearestInteractable();
    }

    private void UpdateNearestInteractable()
    {
        Interactable closest = null;
        float closestDistance = float.MaxValue;

        Vector3 playerCenter = transform.position + Vector3.up * 1.0f;

        for (int i = 0; i < Interactable.AllInteractables.Count; i++)
        {
            Interactable candidate = Interactable.AllInteractables[i];
            if (candidate == null || !candidate.CanInteract(gameObject))
                continue;

            float distance = Vector3.Distance(playerCenter, candidate.GetInteractionPosition());
            if (distance <= candidate.interactRange && distance < closestDistance)
            {
                closestDistance = distance;
                closest = candidate;
            }
        }

        if (closest != currentInteractable)
        {
            currentInteractable = closest;

            if (currentInteractable != null)
            {
                Debug.Log($"[PlayerInteraction] In range: {currentInteractable.name}");
                interactionUI.Show(currentInteractable);
            }
            else
            {
                interactionUI.Hide();
            }
        }
        else if (currentInteractable != null && !currentInteractable.CanInteract(gameObject))
        {
            currentInteractable = null;
            interactionUI.Hide();
        }
    }

    public void TryInteract()
    {
        if (currentInteractable == null || !currentInteractable.CanInteract(gameObject))
        {
            Debug.Log("[PlayerInteraction] TryInteract called, but no interactable in range.");
            return;
        }

        Debug.Log($"[PlayerInteraction] Interacting with: {currentInteractable.name}");
        currentInteractable.Interact(gameObject);

        if (animatorManager != null)
        {
            animatorManager.PlayInteract();
        }

        if (!currentInteractable.CanInteract(gameObject))
        {
            currentInteractable = null;
            interactionUI.Hide();
        }
    }
}

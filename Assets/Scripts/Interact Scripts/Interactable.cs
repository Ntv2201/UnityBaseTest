using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public static readonly List<Interactable> AllInteractables = new List<Interactable>();

    [Header("Interaction Settings")]
    public string interactionPrompt = "Interact";
    public float interactRange = 2.5f;
    public bool canInteract = true;

    [Header("UI Icon Anchor")]
    public Transform iconAnchor;
    public Vector3 iconOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Events")]
    public UnityEvent onInteract;

    private Renderer cachedRenderer;
    private Collider cachedCollider;

    protected virtual void OnEnable()
    {
        if (!AllInteractables.Contains(this))
        {
            AllInteractables.Add(this);
        }
    }

    protected virtual void OnDisable()
    {
        AllInteractables.Remove(this);
    }

    public virtual bool CanInteract(GameObject interactor)
    {
        return canInteract && isActiveAndEnabled;
    }

    public virtual Vector3 GetInteractionPosition()
    {
        if (iconAnchor != null)
            return iconAnchor.position;

        if (cachedRenderer == null)
            cachedRenderer = GetComponent<Renderer>();
        if (cachedRenderer != null)
            return cachedRenderer.bounds.center;

        if (cachedCollider == null)
            cachedCollider = GetComponent<Collider>();
        if (cachedCollider != null)
            return cachedCollider.bounds.center;

        return transform.position;
    }

    public virtual Vector3 GetIconWorldPosition()
    {
        return GetInteractionPosition() + iconOffset;
    }

    public virtual void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor))
            return;

        onInteract?.Invoke();
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GetInteractionPosition(), interactRange);
    }
}

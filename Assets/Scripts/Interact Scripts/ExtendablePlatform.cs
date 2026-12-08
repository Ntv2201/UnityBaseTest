using UnityEngine;

public class ExtendablePlatform : MonoBehaviour
{
    public enum ExtendMode
    {
        Slide,
        Rotate,
        Scale
    }
    

    [Header("Platform Settings")]
    public ExtendMode mode = ExtendMode.Slide;
    public bool startRetracted = true;
    public float speed = 5f;
    public bool disableColliderWhenRetracted = true;

    [Header("Slide Settings")]
    public Vector3 extendedPositionOffset = new Vector3(0f, 0f, 1.5f);

    [Header("Rotate Settings")]
    public Vector3 extendedRotationOffset = new Vector3(90f, 0f, 0f);

    [Header("Scale Settings")]
    public Vector3 retractedScale = Vector3.zero;

    [SerializeField] private bool isExtended;

    private Vector3 retractedPos;
    private Vector3 extendedPos;
    private Quaternion retractedRot;
    private Quaternion extendedRot;
    private Vector3 targetFullScale;
    private Collider platformCollider;

    private void Awake()
    {
        platformCollider = GetComponent<Collider>();

        retractedPos = transform.localPosition;
        extendedPos = retractedPos + extendedPositionOffset;

        retractedRot = transform.localRotation;
        extendedRot = retractedRot * Quaternion.Euler(extendedRotationOffset);

        targetFullScale = transform.localScale;

        isExtended = !startRetracted;
        ApplyStateImmediate();
    }

    private void Update()
    {
        switch (mode)
        {
            case ExtendMode.Slide:
                Vector3 targetPos = isExtended ? extendedPos : retractedPos;
                transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, speed * Time.deltaTime);
                break;

            case ExtendMode.Rotate:
                Quaternion targetRot = isExtended ? extendedRot : retractedRot;
                transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, speed * Time.deltaTime);
                break;

            case ExtendMode.Scale:
                Vector3 targetScale = isExtended ? targetFullScale : retractedScale;
                transform.localScale = Vector3.Lerp(transform.localScale, targetScale, speed * Time.deltaTime);
                break;
        }
    }

    public void Extend()
    {
        SetExtended(true);
    }

    public void Retract()
    {
        SetExtended(false);
    }

    public void Toggle()
    {
        SetExtended(!isExtended);
    }

    public void SetExtended(bool extended)
    {
        isExtended = extended;
        if (disableColliderWhenRetracted && platformCollider != null)
        {
            platformCollider.enabled = isExtended;
        }
    }

    private void ApplyStateImmediate()
    {
        if (mode == ExtendMode.Slide)
        {
            transform.localPosition = isExtended ? extendedPos : retractedPos;
        }
        else if (mode == ExtendMode.Rotate)
        {
            transform.localRotation = isExtended ? extendedRot : retractedRot;
        }
        else if (mode == ExtendMode.Scale)
        {
            transform.localScale = isExtended ? targetFullScale : retractedScale;
        }

        if (disableColliderWhenRetracted && platformCollider != null)
        {
            platformCollider.enabled = isExtended;
        }
    }
}

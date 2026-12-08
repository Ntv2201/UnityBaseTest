using Unity.Mathematics;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    InputManager inputManager;
    public Transform targetTransform;       // the object Camera will follow
    public Transform cameraPivot;           // the object camera uses to look up and down
    public Transform cameraTransform;       // the transform of the actual camera object
    public LayerMask collisionLayer;        // the layer camera will collide with
    private float defaultPosition;
    private Vector3 cameraFollowVelocity = Vector3.zero;
    private Vector3 cameraVectorPosition;

    
    public float cameraCollisionOffset = 0.2f;      // how much the cam will jump off of object its colliding with
    public float minimumCollisionOffset = 0.2f;
    public float cameraCollisionRadius = 2f;
    public float followSpeed = 0.2f;
    public float cameraLookSpeed = 0.2f;
    public float cameraPivotSpeed = 0.2f;
    private float minimumPivotAngle = -35;
    private float maximumPivotAngle = 35;
    
    public float lookAngle; // look up and down
    public float pivotAngle; // look left and right

    private void Awake()
    {
        inputManager = FindAnyObjectByType<InputManager>();
        targetTransform = FindAnyObjectByType<PlayerManager>().transform;
        cameraTransform = Camera.main.transform;
        defaultPosition = cameraTransform.localPosition.z;

    }

    public void HandleAllCameraMovement()
    {
        FollowTarget();
        RotateCamera();
        HandleCameraCollision();
    }

    private void FollowTarget()
    {
        Vector3 targetPosition = Vector3.SmoothDamp(
                                transform.position, 
                                targetTransform.position, 
                                ref cameraFollowVelocity, 
                                followSpeed);

        transform.position = targetPosition;
    }

    private void RotateCamera()
    {
        lookAngle = lookAngle + (inputManager.cameraInputX * cameraLookSpeed);
        pivotAngle = pivotAngle - (inputManager.cameraInputY * cameraPivotSpeed);

        pivotAngle = Mathf.Clamp(pivotAngle, minimumPivotAngle, maximumPivotAngle);

        transform.rotation = Quaternion.Euler(0f, lookAngle, 0f);
        cameraPivot.localRotation = Quaternion.Euler(pivotAngle, 0f, 0f);

    }

    private void HandleCameraCollision()
    {
        float targetPosition = defaultPosition;
        RaycastHit hit;
        Vector3 direction = cameraTransform.position - cameraPivot.position;
        direction.Normalize();

        if(Physics.SphereCast(cameraPivot.transform.position, 
                            cameraCollisionRadius, direction, 
                            out hit, Mathf.Abs(targetPosition), 
                            collisionLayer))
        {
            float distance = Vector3.Distance(cameraPivot.position, hit.point);
            targetPosition =  -(distance - cameraCollisionRadius);
        }

        if(Mathf.Abs(targetPosition) < minimumCollisionOffset)
        {
            targetPosition = targetPosition - minimumCollisionOffset;
        }

        cameraVectorPosition.z = Mathf.Lerp(cameraTransform.localPosition.z, targetPosition, 0.2f);
        cameraTransform.localPosition = cameraVectorPosition;
    }
    
}

using UnityEngine;

public class PlayerLocomotion : MonoBehaviour
{
    InputManager inputManager;
    Transform cameraObject;
    Vector3 moveDirection;
    Rigidbody playerRigidbody;
    AnimatorManager animatorManager;

    public bool isJumping;
    public bool isGrounded;

    [Header("Movement Settings")]
    public float moveSpeed = 7;
    public float rotationSpeed = 10;

    [Header("Jump Settings")]
    public float jumpHeight = 2f;
    public float gravityMultiplier = 2f;
    public float groundCheckRadius = 0.3f;
    public float groundCheckDistance = 0.35f;
    public LayerMask groundLayer;

    private float jumpTimer;

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerRigidbody = GetComponent<Rigidbody>();
        cameraObject = Camera.main.transform; 
        animatorManager = GetComponent<AnimatorManager>();
    }

    public void HandleAllMovement()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleRotation();
        HandleGravity();
    }

    private void HandleGroundCheck()
    {
        int mask = groundLayer.value == 0 ? ~0 : groundLayer.value;
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        RaycastHit[] hits = Physics.SphereCastAll(origin, groundCheckRadius, Vector3.down, groundCheckDistance, mask, QueryTriggerInteraction.Ignore);

        isGrounded = false;
        foreach (RaycastHit hit in hits)
        {
            if (!hit.collider.transform.IsChildOf(transform))
            {
                isGrounded = true;
                break;
            }
        }

        if (isJumping)
        {
            jumpTimer += Time.fixedDeltaTime;
            if (jumpTimer > 0.15f && isGrounded && playerRigidbody.linearVelocity.y <= 0.2f)
            {
                isJumping = false;
                animatorManager.SetJumping(false);
            }
        }
    }

    private void HandleGravity()
    {
        if (!isGrounded && gravityMultiplier > 1f)
        {
            playerRigidbody.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);
        }
    }

    private void HandleMovement()
    {
        moveDirection = cameraObject.forward * inputManager.verticalInput;
        moveDirection = moveDirection + cameraObject.right * inputManager.horizontalInput;
        moveDirection.Normalize();
        moveDirection.y = 0;
        moveDirection = moveDirection * moveSpeed;

        Vector3 movementVelocity = moveDirection;
        movementVelocity.y = playerRigidbody.linearVelocity.y;
        playerRigidbody.linearVelocity = movementVelocity;
    }

    public void HandleJumping()
    {
        if (isGrounded && !isJumping)
        {
            isJumping = true;
            jumpTimer = 0f;
            animatorManager.SetJumping(true);

            Vector3 velocity = playerRigidbody.linearVelocity;
            velocity.y = Mathf.Sqrt(-2f * Physics.gravity.y * gravityMultiplier * jumpHeight);
            playerRigidbody.linearVelocity = velocity;
        }
    }

    private void HandleRotation()
    {
        Vector3 targetDirection = Vector3.zero;
        targetDirection = cameraObject.forward * inputManager.verticalInput;
        targetDirection = targetDirection + cameraObject.right * inputManager.horizontalInput;
        targetDirection.Normalize();
        targetDirection.y = 0;

        if(targetDirection == Vector3.zero)
        {
            targetDirection = transform.forward; // face whatever direction we go
        }

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        Quaternion playerRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        transform.rotation = playerRotation;
    }

    public void StopMovement()
{
    isJumping = false;
    moveDirection = Vector3.zero;

    if (playerRigidbody != null)
    {
        Vector3 vel = playerRigidbody.linearVelocity;
        vel.x = 0f;
        vel.z = 0f;
        playerRigidbody.linearVelocity = vel;
    }

    if (animatorManager != null)
    {
        animatorManager.SetJumping(false);
    }


}

}

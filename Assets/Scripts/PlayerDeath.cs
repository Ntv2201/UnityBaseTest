using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private PlayerLocomotion playerLocomotion;
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Behaviour[] extraScriptsToDisable;
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Animator animator;
    [SerializeField] private string dieTriggerName = "Die";

    [Header("Kinematic On Death Settings")]
    [SerializeField] private float groundSettleDelay = 0.08f;
    [SerializeField] private float maxSettleWaitTime = 0.6f;

    [Header("UI Settings")]
    [SerializeField] private CanvasGroup deathScreenGroup;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private float deathAnimDelay = 1.0f;
    [SerializeField] private float fadeDuration = 0.6f;

    [Header("Death Settings")]
    [SerializeField] private LayerMask deathLayer;
    [SerializeField] private LayerMask groundLayer;

    [Header("Collider On Death")]
    [SerializeField] private CapsuleCollider capsuleCollider;
    [SerializeField] private float deadColliderHeight = 0.4f;
    [SerializeField] private float deadColliderRadius = 0.25f;
    [SerializeField] private float deadColliderCenterY = 0.2f;

    private bool isDead = false;

    private void Awake()
    {
        if (playerLocomotion == null) playerLocomotion = GetComponent<PlayerLocomotion>();
        if (playerManager == null) playerManager = GetComponent<PlayerManager>();
        if (inputManager == null) inputManager = GetComponent<InputManager>();
        if (playerRigidbody == null) playerRigidbody = GetComponent<Rigidbody>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        if (restartButton != null) restartButton.SetActive(false);

        if (deathScreenGroup != null)
        {
            deathScreenGroup.alpha = 0f;
            deathScreenGroup.interactable = false;
            deathScreenGroup.blocksRaycasts = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;
        if (((1 << other.gameObject.layer) & deathLayer) != 0)
        {
            StartCoroutine(DeathSequence());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;
        if (((1 << collision.gameObject.layer) & deathLayer) != 0)
        {
            StartCoroutine(DeathSequence());
        }
    }

    private IEnumerator DeathSequence()
    {
        isDead = true;

        if (inputManager != null) inputManager.enabled = false;
        if (playerManager != null) playerManager.enabled = false;

        if (playerLocomotion != null)
        {
            playerLocomotion.StopMovement();
            playerLocomotion.enabled = false;
        }

        foreach (Behaviour script in extraScriptsToDisable)
        {
            if (script != null) script.enabled = false;
        }

        // 2. Chơi hoạt ảnh chết
        if (animator != null)
        {
            animator.SetTrigger(dieTriggerName);
        }

        yield return StartCoroutine(LockRigidbodyWhenGrounded());

        if (deathAnimDelay > 0f)
        {
            yield return new WaitForSeconds(deathAnimDelay);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (deathScreenGroup != null)
        {
            deathScreenGroup.blocksRaycasts = true;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                deathScreenGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }

            deathScreenGroup.alpha = 1f;
            deathScreenGroup.interactable = true;
        }

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }

    private IEnumerator LockRigidbodyWhenGrounded()
{
    if (playerRigidbody == null || playerRigidbody.isKinematic) yield break;

    playerRigidbody.useGravity = true;
    playerRigidbody.linearVelocity = new Vector3(0f, playerRigidbody.linearVelocity.y, 0f);

    int mask = groundLayer.value == 0 ? ~0 : groundLayer.value;
    float waited = 0f;

    while (waited < maxSettleWaitTime)
    {
        yield return new WaitForFixedUpdate();
        waited += Time.fixedDeltaTime;

        Bounds b = capsuleCollider.bounds;
        bool grounded = Physics.Raycast(b.center, Vector3.down, b.extents.y + 0.1f,
                                        mask, QueryTriggerInteraction.Ignore);

        if (grounded && Mathf.Abs(playerRigidbody.linearVelocity.y) < 0.25f)
        {
            yield return new WaitForSeconds(groundSettleDelay);
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;
            playerRigidbody.isKinematic = true; // chỉ khóa khi đã chạm đất
            yield break;
        }
    }
}

    private void AdjustColliderForDeath()
{
    if (capsuleCollider == null)
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
    }

    if (capsuleCollider != null)
    {
        capsuleCollider.height = deadColliderHeight;
        capsuleCollider.radius = deadColliderRadius;
        capsuleCollider.center = new Vector3(
            capsuleCollider.center.x,
            deadColliderCenterY,
            capsuleCollider.center.z
        );
    }
}

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
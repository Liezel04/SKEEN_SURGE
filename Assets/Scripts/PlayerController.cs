using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Locomotion & Camera")]
    [SerializeField] private float standardMoveSpeed = 6.0f;
    [SerializeField] private float mouseSensitivity = 2.0f;
    [SerializeField] private Transform cameraTransform;

    [Header("Zone Settings")]
    [SerializeField] private float bossSlowRadius = 10.0f;
    [SerializeField] private float slowedMoveSpeed = 3.0f;

    [Header("Dash Settings")]
    [SerializeField] private float dashDistance = 7.0f;
    [SerializeField] private float dashCooldown = 1.5f;
    [SerializeField] private GameObject dashTeleportPrefab;

    [Header("Animation Links")]
    [SerializeField] private Animator playerAnimator;

    private float currentActiveSpeed;
    private float verticalRotation = 0f;
    private bool isDead = false;
    private float nextDashReadyTime = 0f;

    private void Start()
    {
        // Locks and hides the system cursor to enable relative mouse-look mechanics.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentActiveSpeed = standardMoveSpeed;
    }

    private void Update()
    {
        if (isDead) return;

        HandleMouseLookAngles();
        EvaluateBossProximityPressure();
        HandleStandardWASD();

        // Checks for active input triggers mapped to the dash execution window.
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (Time.time >= nextDashReadyTime)
            {
                ExecuteTeleportVisualDash();
                nextDashReadyTime = Time.time + dashCooldown;
            }
        }
    }

    public void FreezeMovementOnDeath()
    {
        isDead = true;
    }

    private void EvaluateBossProximityPressure()
    {
        bool insideBossDangerBubble = false;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        // Loops through all active enemies to search for proximity to the specific boss entity.
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null && enemy.name.Contains("Warrok"))
            {
                float distanceToBoss = Vector3.Distance(transform.position, enemy.transform.position);
                if (distanceToBoss <= bossSlowRadius)
                {
                    insideBossDangerBubble = true;
                    break;
                }
            }
        }

        currentActiveSpeed = insideBossDangerBubble ? slowedMoveSpeed : standardMoveSpeed;
    }

    private void HandleMouseLookAngles()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }

    private void HandleStandardWASD()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;
        transform.Translate(moveDirection * currentActiveSpeed * Time.deltaTime, Space.World);

        if (playerAnimator != null)
        {
            bool isMoving = (moveX != 0 || moveZ != 0);
            playerAnimator.SetBool("IsMoving", isMoving);
        }
    }

    private void ExecuteTeleportVisualDash()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        Vector3 dashDirection = (transform.right * moveX + transform.forward * moveZ).normalized;

        // Default to forward orientation if no directional input vector exists during execution.
        if (dashDirection == Vector3.zero) dashDirection = transform.forward;

        if (dashTeleportPrefab != null)
        {
            Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z);
            GameObject teleportVFX = Instantiate(dashTeleportPrefab, spawnPosition, Quaternion.identity);
            Destroy(teleportVFX, 2.0f);
        }

        transform.position += dashDirection * dashDistance;
    }
}


































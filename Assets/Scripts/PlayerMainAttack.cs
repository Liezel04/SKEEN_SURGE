using System.Collections;
using UnityEngine;

public class PlayerMainAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float attackCooldown = 0.3f;

    [Header("Animation Links")]
    [SerializeField] private Animator playerAnimator;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource playerAudioSource;
    [SerializeField] private AudioClip plasmaSnipeSound;

    private float nextAttackTime = 0f;
    private Coroutine audioCutoutCoroutine;
    private PlayerHealth healthSystem;

    void Start()
    {
        healthSystem = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        // Cancels all input checks if the player is marked as dead.
        if (healthSystem != null && healthSystem.IsDead()) return;

        // Checks for primary fire input parameters and cooldown availability.
        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
        {
            ExecuteLightningSnipe();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void ExecuteLightningSnipe()
    {
        if (projectilePrefab == null || firePoint == null) return;

        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("Attack");
        }

        // Manages overlapping sound clips by clipping audio playback tracking states.
        if (playerAudioSource != null && plasmaSnipeSound != null)
        {
            if (audioCutoutCoroutine != null) StopCoroutine(audioCutoutCoroutine);
            playerAudioSource.clip = plasmaSnipeSound;
            playerAudioSource.Play();
            audioCutoutCoroutine = StartCoroutine(AudioTimerCutoutRoutine(0.4f));
        }

        // Instantiates the bolt prefab and apply velocity vectors along the forward orientation path.
        GameObject bolt = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bolt.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.forward * 35.0f;
        }
    }

    private IEnumerator AudioTimerCutoutRoutine(float durationSeconds)
    {
        yield return new WaitForSeconds(durationSeconds);
        if (playerAudioSource != null)
        {
            playerAudioSource.Stop();
        }
    }
}




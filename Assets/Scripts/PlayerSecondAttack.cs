using UnityEngine;

public class PlayerSecondAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float blastRadius = 6.0f;
    [SerializeField] private int blastDamage = 45;
    [SerializeField] private float blastCooldown = 7.0f;

    [Header("Visual Effects Link")]
    [SerializeField] private GameObject slamVisualPrefab;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip laserBlastSound;

    private float nextBlastReadyTime = 0f;

    private void Update()
    {
        // Monitors Right-Click mouse inputs and check action cooldown parameters.
        if (Input.GetMouseButtonDown(1))
        {
            if (Time.time >= nextBlastReadyTime)
            {
                ExecuteGroundSlamBlast();
                nextBlastReadyTime = Time.time + blastCooldown;
            }
        }
    }

    private void ExecuteGroundSlamBlast()
    {
        // Plays the blast clip asset on an independent spatial audio tracking location channel.
        if (laserBlastSound != null)
        {
            AudioSource.PlayClipAtPoint(laserBlastSound, transform.position, 1.0f);
        }

        // Instantiates area-of-effect visual feedback prefabs slightly above the arena floor.
        if (slamVisualPrefab != null)
        {
            Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z);
            GameObject slamVFX = Instantiate(slamVisualPrefab, spawnPosition, Quaternion.identity);
            Destroy(slamVFX, 3.0f);
        }

        // Queries all overlapping colliders within the defined radius blast zone.
        Collider[] enemiesCaught = Physics.OverlapSphere(transform.position, blastRadius);
        foreach (Collider target in enemiesCaught)
        {
            // Apploes damage metrics to entities matching the hostile designation parameters.
            if (target.CompareTag("Enemy"))
            {
                target.gameObject.SendMessage("TakeDamage", blastDamage, SendMessageOptions.DontRequireReceiver);
            }
        }
    }
}








using UnityEngine;

public class MagicProjectile : MonoBehaviour
{
    [Header("Impact Settings")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private int damageAmount = 25;

    private static int hitComboCounter = 0;
    private Transform playerTransform;
    private bool hasHitPlayer = false;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        // Distance scan check for enemy projectiles to bypass collider bugs
        if (playerTransform != null && !hasHitPlayer && !gameObject.name.Contains("MagicBlast_Test"))
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= 1.8f)
            {
                hasHitPlayer = true;
                HandleTargetResolution(playerTransform.gameObject);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleTargetResolution(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleTargetResolution(other.gameObject);
    }

    private void HandleTargetResolution(GameObject target)
    {
        if (target == null) return;

        // Player attacks hitting an enemy target
        if (target.CompareTag("Enemy") || target.name.Contains("Skeleton") || target.name.Contains("Vampire") || target.name.Contains("Warrok"))
        {
            damageAmount = 60;

            hitComboCounter++;
            if (hitComboCounter >= 3)
            {
                hitComboCounter = 0;
                target.SendMessage("TakeDamage", damageAmount, SendMessageOptions.DontRequireReceiver);
            }
            else
            {
                target.SendMessage("TakeDamageWithoutChain", damageAmount, SendMessageOptions.DontRequireReceiver);
            }

            SpawnImpactVisuals();
            Destroy(gameObject);
            return;
        }

        // Enemy attacks hitting the player target
        if (target.CompareTag("Player") || target.name.Contains("Player") || hasHitPlayer)
        {
            // Safety filter to prevent self-damage from player projectiles
            if (gameObject.name.Contains("MagicBlast_Test"))
            {
                return;
            }

            damageAmount = 15;

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                PlayerHealth playerHealth = playerObj.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damageAmount);
                }
            }

            SpawnImpactVisuals();
            Destroy(gameObject);
            return;
        }

        // Obstacle or environment impact cleanup loop
        if (!target.CompareTag("Player") && !target.CompareTag("Enemy") && !target.name.Contains("Vampire") && !target.name.Contains("Skeleton"))
        {
            SpawnImpactVisuals();
            Destroy(gameObject);
        }
    }

    private void SpawnImpactVisuals()
    {
        if (explosionPrefab != null && explosionPrefab != this.gameObject)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, 2.0f);
        }
    }
}














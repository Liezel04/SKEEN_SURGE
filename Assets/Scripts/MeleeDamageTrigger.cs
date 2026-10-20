using UnityEngine;

public class MeleeDamageTrigger : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int damageValue = 10;
    [SerializeField] private float damageInterval = 1.0f;

    private float nextDamageTime = 0f;

    private void Start()
    {
        // Hardcoded combat balance metrics based on enemy type to prevent inspector bugs
        if (gameObject.name.Contains("Warrok"))
        {
            damageValue = 15;
        }
        else if (gameObject.name.Contains("Skeleton"))
        {
            damageValue = 5;
        }
        else
        {
            damageValue = 5;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Cooldown check to prevent damage from triggering every single frame
            if (Time.time >= nextDamageTime)
            {
                PlayerHealth health = other.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.TakeDamage(damageValue);
                }

                nextDamageTime = Time.time + damageInterval;
            }
        }
    }
}





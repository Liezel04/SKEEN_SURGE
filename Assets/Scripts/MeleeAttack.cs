using UnityEngine;
using UnityEngine.AI;

public class MeleeAttack : MonoBehaviour
{
    private EnemyAI baseAI;
    private NavMeshAgent navAgent;
    private float nextAttackTime;

    void Start()
    {
        baseAI = GetComponent<EnemyAI>();
        navAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (baseAI == null || baseAI.isDead || baseAI.isFlinching || baseAI.playerTransform == null || navAgent == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, baseAI.playerTransform.position);

        if (baseAI.combatBehavior == EnemyAI.CombatType.PureMelee)
        {
            // Triggers strike if player is within weapon range bounds
            if (distanceToPlayer <= navAgent.stoppingDistance)
            {
                HandleMeleeAttackExecution();
            }
        }
    }

    private void HandleMeleeAttackExecution()
    {
        // Attack rate limitting check
        if (Time.time >= nextAttackTime)
        {
            // Syncs character animation clip trigger state
            if (baseAI.enemyAnimator != null)
            {
                baseAI.enemyAnimator.SetTrigger("AttackSwipe");
            }

            // Fires overlapping sound effects locally
            AudioSource enemyAudio = GetComponent<AudioSource>();
            if (enemyAudio != null && enemyAudio.clip != null)
            {
                enemyAudio.PlayOneShot(enemyAudio.clip, 1.0f);
            }

            // Deducts raw combat damage from player health system
            if (baseAI.playerTransform != null)
            {
                PlayerHealth health = baseAI.playerTransform.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.TakeDamage(baseAI.attackDamage);
                }
            }

            nextAttackTime = Time.time + baseAI.attackCooldown;
        }
    }
}





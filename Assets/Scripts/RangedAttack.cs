using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class RangedAttack : MonoBehaviour
{
    [Header("Ranged Attack Settings")]
    [SerializeField] private GameObject rangedProjectilePrefab;
    [SerializeField] private Transform weaponFirePoint;
    [SerializeField] private float rangedCombatRange = 20.0f;

    private EnemyAI baseAI;
    private NavMeshAgent navAgent;
    private float nextAttackTime;

    void Start()
    {
        baseAI = GetComponent<EnemyAI>();
        navAgent = GetComponent<NavMeshAgent>();

        // Keeps the caster at a safe range from the player
        if (navAgent != null)
        {
            navAgent.stoppingDistance = 18.0f;
        }
    }

    void Update()
    {
        if (baseAI == null || baseAI.isDead || baseAI.isFlinching || baseAI.playerTransform == null || navAgent == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, baseAI.playerTransform.position);

        if (baseAI.combatBehavior == EnemyAI.CombatType.RangedStaffCaster)
        {
            if (distanceToPlayer > rangedCombatRange)
            {
                if (navAgent.enabled)
                {
                    navAgent.isStopped = false;
                }
            }
            else
            {
                // Freezes locomotion pathfinding when player is within range bounds
                if (navAgent.enabled)
                {
                    navAgent.isStopped = true;
                    navAgent.velocity = Vector3.zero;
                }

                if (baseAI.enemyAnimator != null)
                {
                    baseAI.enemyAnimator.SetBool("IsMoving", false);
                }

                // Smoothly rotates the caster to track the player target coordinates
                Vector3 lookDirection = (baseAI.playerTransform.position - transform.position).normalized;
                lookDirection.y = 0;
                if (lookDirection != Vector3.zero)
                {
                    transform.rotation = Quaternion.LookRotation(lookDirection);
                }

                // Attacks rate limiting check
                if (Time.time >= nextAttackTime)
                {
                    StartCoroutine(ExecuteDelayedProjectileCast());
                    nextAttackTime = Time.time + baseAI.attackCooldown;
                }
            }
        }
    }

    private IEnumerator ExecuteDelayedProjectileCast()
    {
        // Fires animation state trigger handles layout compatibility
        if (baseAI.enemyAnimator != null)
        {
            baseAI.enemyAnimator.SetTrigger("Attack");
            baseAI.enemyAnimator.SetTrigger("AttackSwipe");
        }

        // Pauses for cast gesture synchronization matching 3D hand mesh
        yield return new WaitForSeconds(0.4f);

        if (baseAI == null || baseAI.isDead || baseAI.isFlinching || baseAI.playerTransform == null) yield break;

        // Plays localized audio feedback loop tracking bounds
        AudioSource enemyAudio = GetComponent<AudioSource>();
        if (enemyAudio != null && enemyAudio.clip != null)
        {
            enemyAudio.PlayOneShot(enemyAudio.clip, 0.8f);
        }

        // Spawns projectile prefab with physics force vectors applied toward player
        if (rangedProjectilePrefab != null && weaponFirePoint != null)
        {
            GameObject spell = Instantiate(rangedProjectilePrefab, weaponFirePoint.position, weaponFirePoint.rotation);
            Rigidbody rb = spell.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 fireDirection = (baseAI.playerTransform.position - weaponFirePoint.position).normalized;
                rb.linearVelocity = fireDirection * 25.0f;
                Destroy(spell, 4.0f);
            }
        }
    }
}










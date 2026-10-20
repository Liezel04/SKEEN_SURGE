using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public enum CombatType { PureMelee, RangedStaffCaster }

    [Header("Identity Settings")]
    [SerializeField] private string monsterName = "Vampire";
    public CombatType combatBehavior = CombatType.PureMelee;

    [Header("Stats")]
    [SerializeField] private int maxHealth = 50;
    [SerializeField] private float moveSpeed = 4.0f;
    public float attackCooldown = 2.0f;
    public int attackDamage = 10;

    [Header("Stun Settings")]
    [SerializeField] private float flinchStunDuration = 0.6f;
    [SerializeField] private float chainLightningRadius = 5.0f;

    [Header("Animation Links")]
    public Animator enemyAnimator;

    private int currentHealth;
    [HideInInspector] public Transform playerTransform;
    private NavMeshAgent navAgent;
    [HideInInspector] public bool isDead = false;
    [HideInInspector] public bool isFlinching = false;

    private void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();

        // Overrides settings at runtime to bypass inspector data corruption bugs
        if (gameObject.name.Contains("Skeleton"))
        {
            monsterName = "Skeleton";
            combatBehavior = CombatType.PureMelee;
            maxHealth = 50;
            attackCooldown = 2.0f;
            attackDamage = 10;

            if (navAgent != null)
            {
                navAgent.speed = 12.0f;
                navAgent.acceleration = 40.0f;
                navAgent.angularSpeed = 360.0f;
                navAgent.stoppingDistance = 1.5f;
            }
        }
        else if (gameObject.name.Contains("Vampire"))
        {
            monsterName = "Vampire";
            combatBehavior = CombatType.RangedStaffCaster;
            maxHealth = 60;
            attackCooldown = 3.5f;
            attackDamage = 15;

            if (navAgent != null)
            {
                navAgent.speed = 4.5f;
                navAgent.acceleration = 12.0f;
                navAgent.stoppingDistance = 6.0f;
            }
        }
        else if (gameObject.name.Contains("Warrok"))
        {
            monsterName = "Warrok";
            combatBehavior = CombatType.PureMelee;
            maxHealth = 150;
            attackCooldown = 3.5f;
            attackDamage = 35;

            if (navAgent != null)
            {
                navAgent.speed = 3.5f;
                navAgent.acceleration = 8.0f;
                navAgent.stoppingDistance = 2.5f;
            }
        }
        else
        {
            if (navAgent != null) navAgent.speed = moveSpeed;
        }

        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        if (isDead || playerTransform == null || isFlinching) return;

        // Pathfinding destination tracking loop
        if (navAgent.enabled && navAgent.isOnNavMesh)
        {
            navAgent.SetDestination(playerTransform.position);

            if (enemyAnimator != null)
            {
                bool isMoving = navAgent.remainingDistance > navAgent.stoppingDistance;
                enemyAnimator.SetBool("IsMoving", isMoving);
            }
        }
    }

    public void TakeDamage(int incomingDamage)
    {
        if (isDead) return;
        currentHealth -= incomingDamage;

        if (currentHealth <= 0)
        {
            ExecuteDeath();
        }
        else
        {
            TriggerChainShockwave();
            StartCoroutine(FlinchStunRoutine());
        }
    }

    public void TakeDamageWithoutChain(int incomingDamage)
    {
        if (isDead) return;
        currentHealth -= incomingDamage;

        if (currentHealth <= 0)
        {
            ExecuteDeath();
        }
        else
        {
            StartCoroutine(FlinchStunRoutine());
        }
    }

    private void TriggerChainShockwave()
    {
        // Searches for nearby enemies to spread lightning stun effects
        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, chainLightningRadius);
        foreach (Collider surroundingObject in nearbyObjects)
        {
            if (surroundingObject.gameObject == this.gameObject) continue;

            if (surroundingObject.CompareTag("Enemy"))
            {
                EnemyAI nearbyEnemy = surroundingObject.GetComponent<EnemyAI>();
                if (nearbyEnemy != null)
                {
                    nearbyEnemy.ForceExternalFlinchStun();
                }
            }
        }
    }

    public void ForceExternalFlinchStun()
    {
        if (isDead || isFlinching) return;
        StartCoroutine(FlinchStunRoutine());
    }

    private IEnumerator FlinchStunRoutine()
    {
        isFlinching = true;

        // Freezes navigation locomotion vectors during hit reaction
        if (navAgent != null)
        {
            navAgent.velocity = Vector3.zero;
            navAgent.enabled = false;
        }

        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("IsMoving", false);
            enemyAnimator.SetTrigger("HitReact");
        }

        yield return new WaitForSeconds(flinchStunDuration);

        if (!isDead)
        {
            isFlinching = false;
            if (navAgent != null)
            {
                navAgent.enabled = true;
                navAgent.isStopped = false;
            }
        }
    }

    private void ExecuteDeath()
    {
        isDead = true;

        AudioSource nativeAudio = GetComponent<AudioSource>();
        if (nativeAudio != null)
        {
            nativeAudio.Stop();
        }

        if (navAgent != null) navAgent.enabled = false;
        if (enemyAnimator != null) enemyAnimator.SetTrigger("Die");

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, 5.0f);
    }
}






















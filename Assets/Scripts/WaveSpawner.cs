using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemyTier
    {
        public string enemyName;
        public GameObject enemyPrefab;
        public int spawnWeight = 1;
    }

    [Header("Enemy Roster Configuration")]
    [SerializeField] private List<EnemyTier> enemyPool = new List<EnemyTier>();
    [SerializeField] private Transform[] spawnPoints;

    [Header("Wave Progression Mechanics (Adjusted dynamically in code)")]
    [Tooltip("The initial grace period delay before wave 1 begins.")]
    [SerializeField] private float initialStartDelay = 10.0f; // Gives the player a head start to kill the first floor monsters

    private int currentWaveNumber = 0;
    private int totalEnemiesToSpawn;
    private int totalEnemiesCurrentlyAlive = 0;
    private bool isWaveActive = false;
    private float timeBetweenWaves = 10.0f; // Keeps the pace fast with 10 second gaps

    private void Start()
    {
        // Checks if there is an anchor point assigned to spawn from
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("WaveSpawner: No Spawn Points assigned in Inspector. Using self as fallback.");
            return;
        }

        StartCoroutine(WaveAutomationRoutine());
    }

    private IEnumerator WaveAutomationRoutine()
    {
        // Waits out the starting timer before kicking off the first official wave
        yield return new WaitForSeconds(initialStartDelay);

        while (true)
        {
            currentWaveNumber++;
            StartCoroutine(SpawnIncomingWave());

            // Sets up a solid 10-second timer across all endless waves
            timeBetweenWaves = 10f;

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private IEnumerator SpawnIncomingWave()
    {
        isWaveActive = true;

        // Starts out with a base spawn sizing and scale up dynamically every round
        totalEnemiesToSpawn = 6 + (currentWaveNumber * 3);
        Debug.Log("WaveSpawner Log: Round " + currentWaveNumber + " active. Spawning " + totalEnemiesToSpawn + " enemies. Next wave interval is " + timeBetweenWaves + " seconds.");

        for (int i = 0; i < totalEnemiesToSpawn; i++)
        {
            // If the field gets too crowded, pauses spawning briefly so the game stays fair 
            while (totalEnemiesCurrentlyAlive >= 16)
            {
                yield return new WaitForSeconds(0.3f);
            }

            SpawnSingleRandomEnemy();
            yield return new WaitForSeconds(Random.Range(0.2f, 0.4f)); // Staggers the spawn timing slightly
        }
        isWaveActive = false;
    }

    private void SpawnSingleRandomEnemy()
    {
        Transform randomGate = null;

        // Pulls the spawn position from our target anchor points list
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            randomGate = spawnPoints[Random.Range(0, spawnPoints.Length)];
        }
        else
        {
            randomGate = this.transform;
        }

        GameObject chosenEnemyPrefab = GetRandomEnemyFromPool();

        // Instantiates the monster copy and keeps track of its life tracking state
        if (chosenEnemyPrefab != null && randomGate != null)
        {
            GameObject spawnedMonster = Instantiate(chosenEnemyPrefab, randomGate.position, randomGate.rotation);
            totalEnemiesCurrentlyAlive++;
            StartCoroutine(MonitorEnemyDeathState(spawnedMonster));
        }
    }

    private GameObject GetRandomEnemyFromPool()
    {
        // Calculates the total probability weight based on individual tier entries
        int totalWeight = 0;
        foreach (var tier in enemyPool) totalWeight += tier.spawnWeight;

        if (totalWeight == 0) return null;

        int randomPick = Random.Range(0, totalWeight);
        int weightCounter = 0;

        // Cycles through the roster weights to pick a random target matching our ratios
        foreach (var tier in enemyPool)
        {
            weightCounter += tier.spawnWeight;
            if (randomPick < weightCounter)
            {
                return tier.enemyPrefab;
            }
        }

        return enemyPool[0].enemyPrefab;
    }

    private IEnumerator MonitorEnemyDeathState(GameObject enemyInstance)
    {
        // Loops continuously as long as the monster exists on screen, then subtract from live counts upon deletion
        while (enemyInstance != null) yield return null;
        totalEnemiesCurrentlyAlive--;
    }
}














using System;
using System.Collections;
using UnityEngine;

// Rename the class AND the file to spawnEnemy.cs
public class spawnEnemy : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject enemyPrefab;   // was EnemyPrefab, renamed for style (you can keep old name if you want)

    [Header("Level → Count rule")]
    public int baseCount = 3;           // Level 1 starts at 3 enemies
    public int perLevelIncrement = 3;   // +3 per level

    [Header("Pacing")]
    public float timeBetweenSpawns = 0.6f;

    [Header("Spawn Position (Method 2)")]
    public float minY = -4f;
    public float maxY = 4f;

    // Event fired when a wave is fully completed (all enemies spawned AND dead)
    public event Action<int> OnWaveCompleted;   // int = level finished

    int currentLevel = 1;
    bool isSpawning;

    // *** NEW: tracking per wave
    int totalToSpawnThisWave;
    int spawnedThisWave;
    int aliveThisWave;

    // *** IMPORTANT: we REMOVE automatic StartWave(1) from Start().
    // GameManager is now responsible for calling StartWave(level).
    // void Start() { StartWave(1); }

    // Called by GameManager (or any controller) to start a wave for a given level
    public void StartWave(int level)
    {
        if (isSpawning) return; // prevent overlapping waves

        currentLevel = Mathf.Max(1, level);

        // Compute how many enemies this level should have
        totalToSpawnThisWave = baseCount + (currentLevel - 1) * perLevelIncrement;

        // Reset counters for this wave
        spawnedThisWave = 0;
        aliveThisWave = 0;

        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        isSpawning = true;

        // Spawn until we’ve reached the planned count
        while (spawnedThisWave < totalToSpawnThisWave)
        {
            SpawnOne();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        isSpawning = false;

        // We don't call OnWaveCompleted *here*.
        // We wait until all alive enemies have died (handled in OnEnemyDied).
        TryCompleteWave();
    }

    void SpawnOne()
    {
        if (enemyPrefab == null) return;

        float x = transform.position.x;           // fixed X (right edge)
        float y = UnityEngine.Random.Range(minY, maxY);  // random Y in range

        Vector3 spawnPos = new Vector3(x, y, 0f);
        GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        spawnedThisWave++;
        aliveThisWave++;

        // *** NEW: subscribe to this enemy's death event to track alive count
        var hp = enemyObj.GetComponent<ManageEnemyHealth>();
        if (hp != null)
        {
            hp.OnEnemyDeath += OnEnemyDied;
        }
    }

    // Called whenever an enemy fires its death event
    void OnEnemyDied(ManageEnemyHealth dead)
    {
        // Unsubscribe to avoid dangling references
        dead.OnEnemyDeath -= OnEnemyDied;

        aliveThisWave--;
        if (aliveThisWave < 0) aliveThisWave = 0; // safety clamp

        TryCompleteWave();
    }

    void TryCompleteWave()
    {
        // Wave is "completed" only when:
        // 1) We're done spawning AND
        // 2) All spawned enemies are dead
        if (!isSpawning &&
            spawnedThisWave == totalToSpawnThisWave &&
            aliveThisWave == 0)
        {
            OnWaveCompleted?.Invoke(currentLevel);
        }
    }
}

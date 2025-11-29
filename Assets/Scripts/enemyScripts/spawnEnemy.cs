using System.Collections;
using UnityEngine;

public class spawnEnemy : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject EnemyPrefab;

    [Header("Level → Count rule")]
    public int baseCount = 3;           // Level 1 starts at 3 enemies
    public int perLevelIncrement = 3;   // +3 per level

    [Header("Pacing")]
    public float timeBetweenSpawns = 0.6f;

    [Header("Spawn Position (Method 2)")]
    public float minY = -4f;
    public float maxY = 4f;

    int currentLevel = 1;
    bool isSpawning;

    void Start()
    {
        StartWave(1);   // test wave 1
    }



    // For now, call this manually or from another script/UI button
    public void StartWave(int level)
    {
        if (isSpawning) return;
        currentLevel = Mathf.Max(1, level);
        int enemiesThisWave = baseCount + (currentLevel - 1) * perLevelIncrement;
        StartCoroutine(SpawnWave(enemiesThisWave));
    }



    IEnumerator SpawnWave(int count)
    {
        isSpawning = true;

        for (int i = 0; i < count; i++)
        {
            SpawnOne();                  // position logic in next step
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        isSpawning = false;
    }

    void SpawnOne()
    {
        if (EnemyPrefab == null) return;

        float x = transform.position.x;                    // fixed X (right edge)
        float y = Random.Range(minY, maxY);                // random Y in range

        Vector3 spawnPos = new Vector3(x, y, 0f);
        Instantiate(EnemyPrefab, spawnPos, Quaternion.identity);
    }
}

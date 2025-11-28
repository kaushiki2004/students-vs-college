using System.Collections;
using UnityEngine;

public class spawnEnemy : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject EnemyPrefab;

    [Header("Level → Count rule")]
    public int baseCount = 5;           // Level 1 starts at 5
    public int perLevelIncrement = 3;   // +3 per level

    [Header("Pacing")]
    public float timeBetweenSpawns = 0.6f;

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
        // Temporary: spawn at this spawner’s position.
        // We’ll make this random in Step B.
        if (EnemyPrefab == null) return;
        Instantiate(EnemyPrefab, transform.position, Quaternion.identity);
    }
}

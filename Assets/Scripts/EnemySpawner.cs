using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs; // Array of enemy types
    public float spawnInterval = 1.5f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;
        
        // Pick random enemy type
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyToSpawn = enemyPrefabs[randomIndex];
        
        // Random spawn position around screen
        Vector3 spawnPos = Random.insideUnitCircle.normalized * 12f;
        spawnPos.z = 0;
        
        Instantiate(enemyToSpawn, spawnPos, Quaternion.identity);
    }
}
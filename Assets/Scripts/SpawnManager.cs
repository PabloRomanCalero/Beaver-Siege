using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 15f; 
    public Transform[] spawnPoints;


    public void InvokeEnemy(int difficulty)
    {
        float newSpawnInterval = spawnInterval / difficulty;
        InvokeRepeating("SpawnEnemy", 5f, newSpawnInterval);
    }

    void SpawnEnemy()
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
}


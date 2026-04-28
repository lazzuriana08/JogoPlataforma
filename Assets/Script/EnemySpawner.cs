using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    [Header("Spawn posição")]
    public float spawnOffsetX = 12f;   
    public float spawnMinY = -2f;
    public float spawnMaxY = 4f;

    [Header("Controle")]
    public float spawnCooldown = 2f;

    public int maxEnemies = 5;
    private int currentEnemies = 0;

    private float lastSpawnTime;

    void Update()
    {
        if (Time.time < lastSpawnTime + spawnCooldown)
            return;

        SpawnEnemy();
        lastSpawnTime = Time.time;
    }

    void SpawnEnemy()
    {
        if (currentEnemies >= maxEnemies)
            return;

        float randomY = Random.Range(spawnMinY, spawnMaxY);

        Vector3 spawnPos = new Vector3(
            player.position.x + spawnOffsetX,
            randomY,
            0
        );

        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        enemy.GetComponent<Enemy>().spawner = this;

        currentEnemies++;
    }

    public void EnemyDied()
    {
        currentEnemies--;
    }
}
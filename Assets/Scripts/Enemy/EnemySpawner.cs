using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] EnemyData[] enemies;
    [SerializeField] private Transform target;
    [SerializeField] private float spawnInterval = 5.0f;

    private BoxCollider spawnArea;
    private bool spawnEnabled = true;
    private float nextSpawnTime = 0f;
    private List<EnemyController> enemyControllers;

    void Awake()
    {
        spawnArea = GetComponentInChildren<BoxCollider>();

        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogError("No enemies assigned to EnemySpawner.");
            spawnEnabled = false;
        }

        enemyControllers = new List<EnemyController>();

        if (spawnArea == null)
        {
            Debug.LogError("No BoxCollider found in children of EnemySpawner.");
            spawnEnabled = false;
        }
    }

    void Update()
    {
        if (target != null)
        {
            if (Time.time >= nextSpawnTime && spawnEnabled)
            {
                SpawnEnemy();
                nextSpawnTime = Time.time + spawnInterval;
            }

            foreach (var enemyController in enemyControllers)
                if (enemyController != null)
                    enemyController.targetPosition = target.position;
        }
    }

    private void SpawnEnemy()
    {
        int direction = Random.Range(0, 4);
        float x, z = 0f;

        switch (direction)
        {
            case 0: // Top
                x = Random.Range(spawnArea.bounds.min.x, spawnArea.bounds.max.x);
                z = spawnArea.bounds.max.z;
                break;
            case 1: // Bottom
                x = Random.Range(spawnArea.bounds.min.x, spawnArea.bounds.max.x);
                z = spawnArea.bounds.min.z;
                break;
            case 2: // Left
                x = spawnArea.bounds.min.x;
                z = Random.Range(spawnArea.bounds.min.z, spawnArea.bounds.max.z);
                break;
            case 3: // Right
                x = spawnArea.bounds.max.x;
                z = Random.Range(spawnArea.bounds.min.z, spawnArea.bounds.max.z);
                break;
            default:
                x = Random.Range(spawnArea.bounds.min.x, spawnArea.bounds.max.x);
                z = spawnArea.bounds.max.z;
                break;
        }

        EnemyData enemyData = enemies[Random.Range(0, enemies.Length)];

        GameObject enemy = Instantiate(
            enemyData.prefab, 
            new Vector3(x, spawnArea.bounds.max.y, z), 
            Quaternion.identity);

        if (enemy.TryGetComponent(out EnemyController enemyController))
        {
            enemyControllers.Add(enemyController);
            enemyController.targetPosition = target.position;
            enemyController.OnDeath += OnEnemyDeath;
        }
    }

    private void OnEnemyDeath(EnemyController controller)
    {
        enemyControllers.Remove(controller);

        controller.OnDeath -= OnEnemyDeath;
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] EnemyData[] enemies;
    [SerializeField] private Transform target;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float spawnInterval = 5.0f;

    [Header("Spawn Area Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float raycastHeight = 100f;
    [SerializeField] private float navMeshSampleRadius = 2f;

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
                if (!SpawnEnemy()) return;
                nextSpawnTime = Time.time + spawnInterval;
            }

            foreach (var enemyController in enemyControllers)
                if (enemyController != null)
                    enemyController.targetPosition = target.position;
        }
    }

    private bool SpawnEnemy()
    {
        Vector3 randomPosition = GetRandomSpawnPosition();
        Vector3 rayOrigin = randomPosition + Vector3.up * raycastHeight;
        EnemyData enemyData = enemies[Random.Range(0, enemies.Length)];

        if (!Physics.Raycast(
            rayOrigin, 
            Vector3.down, 
            out RaycastHit hit, 
            raycastHeight * 2f, 
            groundLayer)) return false;

        if (!NavMesh.SamplePosition(
            hit.point, 
            out NavMeshHit navHit, 
            navMeshSampleRadius, 
            NavMesh.AllAreas)) return false;

        GameObject enemy = Instantiate(
            enemyData.prefab, 
            navHit.position, 
            Quaternion.identity);

        if (enemy.TryGetComponent(out EnemyController enemyController))
        {
            enemyControllers.Add(enemyController);
            enemyController.targetPosition = target.position;
            enemyController.OnDeath += OnEnemyDeath;
        }

        Canvas canvas = enemy.transform.Find("HealthBar").GetComponentInChildren<Canvas>();

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = mainCamera;

        return true;
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector3 center = spawnArea.center;
        Vector3 size = spawnArea.size;

        Vector3 localPosition = new Vector3(
            center.x + Random.Range(-size.x / 2f, size.x / 2f),
            center.y,
            center.z + Random.Range(-size.z / 2f, size.z / 2f)
        );

        return spawnArea.transform.TransformPoint(localPosition);
    }

    private void OnEnemyDeath(EnemyController controller)
    {
        enemyControllers.Remove(controller);

        controller.OnDeath -= OnEnemyDeath;
    }
}

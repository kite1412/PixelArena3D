using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(AttackController))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;

    private Health health;
    private NavMeshAgent navMeshAgent;
    private AttackController attackController;

    public Vector3 targetPosition;
    public Action<EnemyController> OnDeath;

    void Awake()
    {
        health = GetComponent<Health>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        attackController = GetComponent<AttackController>();
    }

    void Update()
    {
        if (targetPosition == null) return;

        navMeshAgent.SetDestination(targetPosition);
    }

    void OnDestroy()
    {
        OnDeath?.Invoke(this);
    }
}

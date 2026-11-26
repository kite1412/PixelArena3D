using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(AttackController))]
public class EnemyController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    [SerializeField] private EnemyData enemyData;

    private Health health;
    private NavMeshAgent navMeshAgent;
    private AttackController attackController;
    private Animator animator;

    private Vector3 lastTargetDirection;
    private float nextAttackTime = 0f;
    public Vector3 targetPosition;
    public Action<EnemyController> OnDeath;

    void Awake()
    {
        health = GetComponent<Health>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        attackController = GetComponent<AttackController>();
        animator = GetComponentInChildren<Animator>();

        navMeshAgent.stoppingDistance = attackController.attackData.range;
        health.MaxHealth = enemyData.health;
    }

    void Update()
    {
        if (targetPosition == null) return;

        Vector3 currentPosition = transform.position;

        lastTargetDirection = (targetPosition - currentPosition).normalized;

        float distance = Vector3.Distance(currentPosition, targetPosition);
        bool shouldMove = distance > navMeshAgent.stoppingDistance;

        navMeshAgent.isStopped = !shouldMove;

        animator.SetFloat(
            SpeedHash, 
            shouldMove ? 1f : 0f,
            0.1f,
            Time.deltaTime);

        if (shouldMove)
        {
            nextAttackTime = 0f;
            navMeshAgent.SetDestination(targetPosition);
        }
        else
        {
            if (nextAttackTime != 0f)
            {
                if (Time.time >= nextAttackTime)
                {
                    animator.SetTrigger(AttackHash);
                    attackController.ExecuteAttack(currentPosition + lastTargetDirection * navMeshAgent.stoppingDistance);
                    nextAttackTime = Time.time + attackController.attackData.cooldown;
                }
            }
            else
                nextAttackTime = Time.time + attackController.attackData.cooldown;
        }
    }

    void OnDestroy()
    {
        OnDeath?.Invoke(this);
    }
}

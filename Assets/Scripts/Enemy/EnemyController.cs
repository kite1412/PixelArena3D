using System;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;

    private Health health;

    public Action<EnemyController> OnDeath;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnDestroy()
    {
        OnDeath?.Invoke(this);
    }
}

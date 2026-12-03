using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float MaxHealth = 100f;

    private float currentHealth;

    public event Action<float> OnHealthChanged;
    public event Action<float> OnDamageTaken;
    public event Action OnDeath;

    void Start()
    {
        currentHealth = MaxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, MaxHealth);
        OnHealthChanged?.Invoke(currentHealth);
        OnDamageTaken?.Invoke(damage);

        if (currentHealth == 0)
        {
            OnDeath?.Invoke();
        }
    }
}

using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    public float PlayerMaxHealth = 100;
    public float PlayerCurrentHealth { get; private set; }

    public event Action<float> OnPlayerHealthChanged;

    void Awake()
    {
        PlayerCurrentHealth = PlayerMaxHealth;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ChangePlayerHealth(float newHealth)
    {
        PlayerCurrentHealth = Mathf.Clamp(newHealth, 0, PlayerMaxHealth);
        OnPlayerHealthChanged?.Invoke(newHealth);
    }
}

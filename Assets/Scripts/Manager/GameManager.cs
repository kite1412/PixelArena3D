using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    public float PlayerMaxHealth = 100;
    public float PlayerCurrentHealth { get; private set; }
    public bool IsPaused { get; private set; }
    public int Score { get; private set; } = 0;

    public event Action<float> OnPlayerHealthChanged;
    public event Action OnGameOver;
    public event Action<int> OnScoreChanged;

    void Awake()
    {
        PlayerCurrentHealth = PlayerMaxHealth;
        LockCursor();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Cursor.lockState == CursorLockMode.Locked)
                UnlockCursor();
            else
                LockCursor();
        }
    }

    public void ChangePlayerHealth(float newHealth)
    {
        PlayerCurrentHealth = Mathf.Clamp(newHealth, 0, PlayerMaxHealth);
        OnPlayerHealthChanged?.Invoke(newHealth);
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        UnlockCursor();
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        LockCursor();
    }

    public void GameOver()
    {
        PauseGame();
        OnGameOver?.Invoke();
    }

    public void AddScore(int points = 1)
    {
        Score += points;
        OnScoreChanged?.Invoke(Score);
    }

    public void RestartGame()
    {
        ResumeGame();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

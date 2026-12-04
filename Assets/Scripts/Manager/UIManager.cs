using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image healthBarFill;
    [SerializeField] private GameObject pausePanel;
    
    private float initialHealthBarFillWidth;

    void Start()
    {
        initialHealthBarFillWidth = healthBarFill.rectTransform.sizeDelta.x;

        GameManager.Instance.OnPlayerHealthChanged += UpdateHealthBar;
    }
    
    private void UpdateHealthBar(float newHealth)
    {
        Vector2 newSize = healthBarFill.rectTransform.sizeDelta;
        float health = HealthBarUtil.UpdateHealthBar(newHealth, 
            GameManager.Instance.PlayerMaxHealth, 
            initialHealthBarFillWidth);
        
        newSize.x = health;

        healthBarFill.rectTransform.sizeDelta = newSize;
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        GameManager.Instance.PauseGame();
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        GameManager.Instance.ResumeGame();
    }
}

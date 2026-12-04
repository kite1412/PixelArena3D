using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image healthBarFill;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    
    private float initialHealthBarFillWidth;

    void Start()
    {
        initialHealthBarFillWidth = healthBarFill.rectTransform.sizeDelta.x;

        GameManager.Instance.OnPlayerHealthChanged += UpdateHealthBar;
        GameManager.Instance.OnGameOver += ShowGameOverPanel;
        GameManager.Instance.OnScoreChanged += UpdateScoreText;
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

    public void ShowGameOverPanel()
    {
        gameOverPanel.transform.Find("FinalScore").GetComponent<TextMeshProUGUI>().text = 
            "Final Score: " + GameManager.Instance.Score.ToString();
        gameOverPanel.SetActive(true);
    }

    private void UpdateScoreText(int newScore)
    {
        scoreText.text = "Score: " + newScore.ToString();
    }
}

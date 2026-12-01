using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image healthBarFill;
    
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
}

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
        float healthPercentage = Mathf.Clamp01(newHealth / GameManager.Instance.PlayerMaxHealth);
        Vector2 newSize = healthBarFill.rectTransform.sizeDelta;
        newSize.x = initialHealthBarFillWidth * healthPercentage;

        healthBarFill.rectTransform.sizeDelta = newSize;
    }
}

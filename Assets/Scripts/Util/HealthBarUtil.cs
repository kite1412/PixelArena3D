using UnityEngine;

public class HealthBarUtil
{
    public static float UpdateHealthBar(float newHealth, float maxHealth, float healthBarFillMaxWidth)
    {
        float healthPercentage = Mathf.Clamp01(newHealth / maxHealth);

        return healthPercentage * healthBarFillMaxWidth;
    }    
}

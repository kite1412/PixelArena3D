using System.Collections;
using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private float duration = 1f;
    [SerializeField] private float moveSpeed = 1f;

    private Vector3 moveDirection = Vector3.up;

    public void Initialize(float damage)
    {
        damageText.SetText("-{0}", damage);
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        float elapsedTime = 0f;
        Color originalColor = damageText.color;

        while (elapsedTime < duration)
        {
            float deltaTime = Time.deltaTime;
            elapsedTime += deltaTime;

            transform.position += deltaTime * moveSpeed * moveDirection;

            Debug.Log($"Popup Position: {transform.position}");

            float alpha = 1f - elapsedTime / duration;

            damageText.color = new Color(
                originalColor.r,
                originalColor.g,
                originalColor.b,
                alpha
            );

            yield return null;
        }
    }
}

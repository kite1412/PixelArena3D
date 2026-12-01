using System;
using System.Collections;
using UnityEngine;

public class AnimationUtil
{
    public static IEnumerator FadeOut(Renderer renderer, float duration = 1f, Action onComplete = null)
    {
        float elapsedTime = 0f;
        Color originalColor = renderer.material.color;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            originalColor.a = Mathf.Lerp(1f, 0f, elapsedTime / duration);
            renderer.material.color = originalColor;

            yield return null;
        }

        onComplete?.Invoke();
    }
}

using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    private EnemyController enemyController;

    private void Awake()
    {
        enemyController = GetComponentInParent<EnemyController>();
    }

    public void FadeOutAndDestroy()
    {
        enemyController.FadeOutAndDestroy();
    }
}

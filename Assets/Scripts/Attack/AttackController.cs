using UnityEngine;

public class AttackController : MonoBehaviour
{
    private static readonly float zOffsetFactor = 0.5f;

    public AttackData attackData;
    [SerializeField] private LayerMask targetLayer;

    public bool CanAttack => (nextAttackTime + attackData.cooldown) <= Time.time;
    private float nextAttackTime = 0f;

    /// <summary>
    /// Executes an attack relative to the current position.
    /// </summary>
    /// <param name="position">The world position of the attack trigger</param>
    /// <returns>Total number of targets hit</returns>
    public int ExecuteAttack(Vector3 position)
    {
        if (!CanAttack) return 0;

        Vector3 center = position +
            Vector3.up * (attackData.height / 2f) +
            new Vector3(0, 0, zOffsetFactor) * (attackData.range / 2f);

        Collider[] hitColliders = Physics.OverlapBox(
            center,
            new Vector3(attackData.width, attackData.height, attackData.range + zOffsetFactor) / 2f,
            Quaternion.LookRotation(transform.forward),
            targetLayer);

        foreach (Collider target in hitColliders)
        {
            if (target.TryGetComponent(out Health health))
            {
                health.TakeDamage(attackData.damage);
            }
        }

        nextAttackTime = Time.time + attackData.cooldown;

        return hitColliders.Length;
    }

    void OnDrawGizmos()
    {
        Vector3 center = transform.position +
            Vector3.up * (attackData.height / 2f) +
            new Vector3(0, 0, zOffsetFactor) * (attackData.range / 2f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            center, 
            new Vector3(attackData.width, attackData.height, attackData.range + zOffsetFactor));
    }
}

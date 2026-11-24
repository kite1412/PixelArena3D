using UnityEngine;

public class AttackController : MonoBehaviour
{
    [SerializeField] private AttackData attackData;
    [SerializeField] private LayerMask targetLayer;

    private float nextAttackTime = 0f;

    /// <summary>
    /// Executes an attack relative to the current position.
    /// </summary>
    /// <param name="position">The world position of the attack trigger</param>
    /// <returns>Whether attack is executed or not</returns>
    public bool ExecuteAttack(Vector3 position)
    {
        if ((nextAttackTime + attackData.cooldown) > Time.time) return false;

        Vector3 center = position +
            Vector3.up * (attackData.height / 2f) +
            Vector3.forward * (attackData.range / 2f);

            Debug.Log("Attack center: " + center);

        Collider[] hitColliders = Physics.OverlapBox(
            center,
            new Vector3(attackData.width, attackData.height, attackData.range) / 2f,
            Quaternion.LookRotation(position),
            targetLayer);

        foreach (Collider target in hitColliders)
        {
            if (target.TryGetComponent(out Health health))
            {
                health.TakeDamage(attackData.damage);
            }
        }

        nextAttackTime = Time.time + attackData.cooldown;

        return true;
    }

    void OnDrawGizmos()
    {
        Vector3 center = transform.position +
            Vector3.up * (attackData.height / 2f) +
            Vector3.forward * (attackData.range / 2f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, new Vector3(attackData.width, attackData.height, attackData.range));
    }
}

using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Scriptable Objects/AttackData")]
public class AttackData : ScriptableObject
{
    public float damage = 10f;
    public float range = 1f;
    public float width = 1f;
    public float height = 1f;
    public float cooldown = 2f;
}

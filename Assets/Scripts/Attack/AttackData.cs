using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Scriptable Objects/AttackData")]
public class AttackData : ScriptableObject
{
    public float damage = 10f;
    public float range = 2f;
    public float width = 2f;
    public float height = 2f;
    public float cooldown = 2f;
}

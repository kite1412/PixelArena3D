using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string stringName = "Enemy";
    public float health = 20f;
    public float speed = 1f;
    public float height = 2f;
    public float width = 2f;
    public GameObject prefab;
}

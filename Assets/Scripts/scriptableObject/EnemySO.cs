using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "Create Enemy")]
public class EnemySO : ScriptableObject
{
    public string EnemyName;
    public GameObject prefab;
    public int health;
    public float speed;
    public int damage;
    public float attackCooldown = 1f;
    public int scoreValue = 1;
}
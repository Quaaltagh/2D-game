using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public EnemySO data;
    public Transform player;
    public int health;
    public float speed;
    public int damage;
    public float lastAttack;
    public float attackCooldown;

    public void Initialize(EnemySO enemySO)
    {
        data = enemySO;
        health = data.health;
        speed = data.speed;        
        damage = data.damage;      
        attackCooldown = data.attackCooldown;       
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (player == null || data == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= 50f)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            transform.position += direction * data.speed * Time.deltaTime;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (Time.time >= lastAttack + attackCooldown)
        {
            DealDamage(collision.gameObject);
            lastAttack = Time.time;
        }
    }

    void DealDamage(GameObject playerObj)
    {
        Debug.Log(data.EnemyName + " hit player");
        PlayerHealth hp = playerObj.GetComponent<PlayerHealth>();
        if (hp != null) hp.TakeDamage(data.damage);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(1);
            Destroy(collision.gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScore(data.scoreValue);
            Destroy(gameObject);
        }
        
    }
}
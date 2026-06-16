using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("=== BULLET SETTINGS ===")]
    public float speed = 20f;
    public float lifetime = 3f;

    [Tooltip("Tag objek yang TIDAK menghancurkan peluru")]
    public string[] ignoreTags = { "Player", "Bullet" };

    private Vector2 moveDirection;

    private void Start()
    {
        moveDirection = transform.right;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (ShouldIgnore(collision.gameObject)) return;
        Debug.Log("[Bullet] Collision kena: " + collision.gameObject.name);
        Destroy(gameObject);

        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (ShouldIgnore(other.gameObject)) return;
        Debug.Log("[Bullet] Trigger kena: " + other.gameObject.name);
        Destroy(gameObject);
    }

    private bool ShouldIgnore(GameObject obj)
    {
        foreach (string tag in ignoreTags)
        {
            if (obj.CompareTag(tag)) return true;
        }
        return false;
    }
}
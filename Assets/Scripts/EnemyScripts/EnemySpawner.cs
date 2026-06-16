using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public EnemySO enemySO;

    public float spawnInterval = 2f;

    private float timer;

    void Start()
    {
        spawnEnemy();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            spawnEnemy();
            timer = 0f;
        }
    }

    public void spawnEnemy()
    {
        GameObject obj = Instantiate(enemySO.prefab, spawnPoint.position, Quaternion.identity);

        EnemyBehavior enemy = obj.GetComponent<EnemyBehavior>();
        if (enemy != null)
        {
            enemy.Initialize(enemySO);
        }
    }
}

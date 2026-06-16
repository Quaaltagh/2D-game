using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int health = 10;
    public Slider healthBar;

    private void Start()
    {
        healthBar.maxValue = 10;
        healthBar.value = health;
    }

    private void Update()
    {
        healthBar.value = health;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            PlayerDie();
        }
    }

    void PlayerDie()
    {
        Debug.Log("Player Die");
        Destroy(gameObject);
        SceneManager.LoadScene("Main Menu");
    }
}

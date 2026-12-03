
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public string gameOver = "Game over";

    // Keeps EnemyAttack.cs happy and triggers instant death if called
    public void TakeDamage(int damageAmount)
    {
        Die();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Die();
        }
    }

    public void Die()
    {
        SceneManager.LoadScene(gameOver);
    }
}
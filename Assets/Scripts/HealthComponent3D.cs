using UnityEngine;

public class HealthComponent3D : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        Debug.Log("Player healed: " + amount + ", Current Health: " + currentHealth);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Debug.Log("Player died!");

            // Tell GameManager the player died (handles lives, respawn, or Game Over)
            if (GameManager3D.Instance != null)
            {
                GameManager3D.Instance.OnPlayerDeath();
            }

            // Reset health for the next life (so player respawns full)
            currentHealth = maxHealth;
        }
    }
}

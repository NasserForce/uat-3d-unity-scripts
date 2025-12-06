using UnityEngine;

public class UFODamageOnHit : MonoBehaviour
{
    public int damageAmount = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Damage the player
            var health = other.GetComponent<HealthComponent3D>();
            if (health != null)
            {
                health.TakeDamage(damageAmount);
            }
        }
    }
}

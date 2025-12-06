using UnityEngine;
public class HealthPack : MonoBehaviour
{
    public int healAmount = 20;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var health = other.GetComponent<HealthComponent3D>();
            if (health != null) health.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}

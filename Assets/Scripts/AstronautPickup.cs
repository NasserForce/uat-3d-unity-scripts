using UnityEngine;

public class AstronautPickup : MonoBehaviour
{
    public int scoreAmount = 100;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Astronaut picked up by " + other.name);
            if (GameManager3D.Instance != null)
            {
                GameManager3D.Instance.AddScore(scoreAmount);
            }
            Destroy(gameObject);
        }
    }
}

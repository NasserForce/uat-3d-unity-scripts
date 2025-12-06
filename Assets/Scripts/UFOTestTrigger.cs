using UnityEngine;

public class UFOTestTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("UFOTestTrigger OnTriggerEnter with: " + other.name);
    }
}

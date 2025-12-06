using UnityEngine;
public class UFOAIController : MonoBehaviour
{
    public float speed = 8f;
    Transform target;
    void Start() { target = GameObject.FindWithTag("Player").transform; }
    void Update()
    {
        Vector3 dir = (target.position - transform.position).normalized;
        GetComponent<Rigidbody>().MovePosition(transform.position + dir * speed * Time.deltaTime);
    }
}

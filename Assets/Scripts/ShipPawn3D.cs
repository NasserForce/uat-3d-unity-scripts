using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ShipPawn3D : MonoBehaviour
{
    public float moveForce = 10f;
    public float rotationSpeed = 20f; // degrees per sec for yaw/roll/pitch
    public float turboMultiplier = 2f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Inputs
        float forward = Input.GetKey(KeyCode.W) ? 1 : (Input.GetKey(KeyCode.S) ? -1 : 0);
        float yaw = Input.GetKey(KeyCode.A) ? -1 : (Input.GetKey(KeyCode.D) ? 1 : 0);
        float roll = Input.GetKey(KeyCode.Q) ? 1 : (Input.GetKey(KeyCode.E) ? -1 : 0);
        float pitch = Input.GetKey(KeyCode.Z) ? 1 : (Input.GetKey(KeyCode.X) ? -1 : 0);
        bool turbo = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        // Move
        if (forward != 0)
        {
            float actualForce = moveForce * (turbo ? turboMultiplier : 1f);
            rb.AddForce(transform.forward * forward * actualForce);
        }

        // Rotate
        if (yaw != 0)
    rb.AddTorque(Vector3.up * yaw * rotationSpeed * Time.deltaTime);
        if (roll != 0)
            rb.AddTorque(Vector3.forward * roll * rotationSpeed);
        if (pitch != 0)
            rb.AddTorque(Vector3.right * pitch * rotationSpeed);
    }

    void LateUpdate()
    {
        // Enforce Y-axis movement limit from LevelData
        LevelData level = Object.FindFirstObjectByType<LevelData>();
        if (level != null && transform.position.y > level.playerYLimit)
        {
            transform.position = new Vector3(transform.position.x, level.playerYLimit, transform.position.z);
        }
    }
}

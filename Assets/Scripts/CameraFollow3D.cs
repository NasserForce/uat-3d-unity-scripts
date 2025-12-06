using UnityEngine;
public class CameraFollow3D : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 12, -24);
    public float smoothSpeed = 5f;
    public Vector3 lookAtOffset = new Vector3(0, 2, 8);

    public float minOffsetDistance = 10;
    public float maxOffsetDistance = 30;

    void LateUpdate()
    {
        if (!target) return;

        // Allow player to change camera offset with O/L
        float offsetChange = 0;
        if (Input.GetKeyDown(KeyCode.O)) offsetChange = 2;
        if (Input.GetKeyDown(KeyCode.L)) offsetChange = -2;
        Vector3 offsetDir = offset.normalized;
        float offsetMag = Mathf.Clamp(offset.magnitude + offsetChange, minOffsetDistance, maxOffsetDistance);
        offset = offsetDir * offsetMag;

        // Move camera smoothly
        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * smoothSpeed);
        transform.LookAt(target.position + lookAtOffset);
    }
}

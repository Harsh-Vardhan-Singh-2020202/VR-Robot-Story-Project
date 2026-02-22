using UnityEngine;

public class DebugSphere : MonoBehaviour
{
    public float radius = 0.5f;
    public float arrowLength = 1.2f;
    public Color sphereColor = Color.green;
    public Color arrowColor = Color.cyan;

    void OnDrawGizmos()
    {
        // Sphere
        Gizmos.color = sphereColor;
        Gizmos.DrawWireSphere(transform.position, radius);

        // Facing arrow (XZ only)
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        if (forward.sqrMagnitude < 0.001f)
            return;

        Vector3 start = transform.position;
        Vector3 end = start + forward * arrowLength;

        Gizmos.color = arrowColor;
        Gizmos.DrawLine(start, end);

        // Arrow head
        Vector3 right = Quaternion.Euler(0, 150, 0) * forward;
        Vector3 left = Quaternion.Euler(0, -150, 0) * forward;

        Gizmos.DrawLine(end, end + right * 0.25f);
        Gizmos.DrawLine(end, end + left * 0.25f);
    }
}
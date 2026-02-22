using UnityEngine;
using UnityEngine.Animations.Rigging;

public class HeadAimWeightController : MonoBehaviour
{
    public MultiAimConstraint headAimConstraint;

    public Transform target;
    public Transform bodyRoot;

    public float activeAngle = 100f;
    public float activeDistance = 3f;
    public float smoothSpeed = 6f;

    public bool isOn = false;

    void Update()
    {
        if (!headAimConstraint || !target || !bodyRoot)
            return;

        if (!isOn)
        {
            if (headAimConstraint.weight != 0)
                headAimConstraint.weight = 0;
            return;
        }

        Vector3 toTarget = target.position - bodyRoot.position;

        float distance = toTarget.magnitude;

        // Distance check
        if (distance > activeDistance)
        {
            headAimConstraint.weight = Mathf.MoveTowards(
                headAimConstraint.weight,
                0f,
                Time.deltaTime * smoothSpeed
            );
            return;
        }

        toTarget.y = 0f;

        if (toTarget.sqrMagnitude < 0.001f)
            return;

        float angle = Vector3.SignedAngle(
            bodyRoot.forward,
            toTarget,
            Vector3.up
        );

        float desiredWeight = Mathf.Abs(angle) <= activeAngle ? 1f : 0f;

        headAimConstraint.weight = Mathf.MoveTowards(
            headAimConstraint.weight,
            desiredWeight,
            Time.deltaTime * smoothSpeed
        );
    }
}
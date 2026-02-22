using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using static RobotAnimatorController;

public class Navigator : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public Animator animator;
    public AudioSource audioSource;
    public RobotSequenceRunner sequenceRunner;

    [Header("Destination")]
    public Transform pointOfInterest;
    public float stopDistance = 0.5f;

    [Header("Movement Parameters")]
    public float turnSpeed = 8f;
    public float defaultSpeed = 3.5f;

    [Header("Final Facing")]
    public float finalTurnDuration = 1f;

    [Header("Footsteps")]
    public AudioClip footstepClip;
    public float stepInterval = 0.4f; // time between steps
    public Vector2 pitchRange = new Vector2(0.95f, 1.05f);
    public Vector2 volumeRange = new Vector2(0.8f, 1.0f);

    float stepTimer;

    public void StartMovingTo(Transform target, float duration)
    {
        // Calculate required speed based on distance and duration
        float distance = Vector3.Distance(transform.position, target.position);
        float requiredSpeed = distance / duration;

        agent.speed = requiredSpeed;

        StartCoroutine(PlayMovingRoutine());
        pointOfInterest = target;
    }

    IEnumerator PlayMovingRoutine()
    {
        animator.SetInteger("actionState", 0);

        // wait ONE FRAME so Animator can transition
        yield return null;

        animator.SetInteger("actionState", (int)AnimState.None);
    }

    // Update is called once per frame
    void Update()
    {
        if (!pointOfInterest)
        {
            animator.SetBool("running", false);
            animator.SetBool("turning", false);
            return;
        }

        Vector3 agentPos = agent.transform.position;
        Vector3 targetPos = pointOfInterest.position;

        agentPos.y = 0f;
        targetPos.y = 0f;

        if (Vector3.Distance(agentPos, targetPos) <= stopDistance)
        {
            agent.ResetPath();
            animator.SetBool("running", false);

            Transform targetToRotateTo = pointOfInterest;
            pointOfInterest = null;

            StartCoroutine(RotateThenContinue(targetToRotateTo));
            
            return;
        }

        agent.SetDestination(pointOfInterest.position);

        Vector3 velocity = agent.velocity;
        velocity.y = 0f;

        // Animation
        float speed = velocity.magnitude;
        bool nonZeroSpeed = speed > 0.1f;
        animator.SetBool("running", nonZeroSpeed);

        // Smooth rotation to face movement
        if (velocity.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(velocity);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                turnSpeed * Time.deltaTime
            );
        }

        // Foot steps
        HandleFootsteps();
    }

    void HandleFootsteps()
    {
        if (!audioSource || !footstepClip)
            return;

        if (agent.velocity.magnitude > 0.1f && agent.hasPath)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
                audioSource.volume = Random.Range(volumeRange.x, volumeRange.y);

                audioSource.PlayOneShot(footstepClip);

                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    IEnumerator RotateThenContinue(Transform target)
    {
        if (!target)
        {
            sequenceRunner?.OnDestinationReached();
            yield break;
        }

        Vector3 forward = target.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
        {
            sequenceRunner?.OnDestinationReached();
            yield break;
        }

        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation(forward);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / finalTurnDuration;

            float angle = Quaternion.Angle(transform.rotation, targetRot);
            float direction = Vector3.SignedAngle(
                transform.forward,
                targetRot * Vector3.forward,
                Vector3.up
            );

            animator.SetBool("turning", true);

            transform.rotation = Quaternion.Slerp(startRot, targetRot, t);

            yield return null;
        }

        transform.rotation = targetRot;

        animator.SetBool("turning", false);

        sequenceRunner?.OnDestinationReached();
    }
}

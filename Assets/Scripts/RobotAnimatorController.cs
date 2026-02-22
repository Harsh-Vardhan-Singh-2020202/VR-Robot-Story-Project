using System.Collections;
using UnityEngine;

public class RobotAnimatorController : MonoBehaviour
{
    public enum AnimState
    {
        None = -1,
        StandingIdle = 0,
        CrouchingIdle = 1,
        Working1 = 2,
        Working2 = 3,
        Working3 = 4,
        Working4 = 5,
        Nervous1 = 6,
        Nervous2 = 7,
        Nervous3 = 8,
        Talking1 = 9,
        Talking2 = 10,
        Terrified1 = 11,
        Surprised1 = 12,
        Relieved1 = 13
    }

    public Animator animator;

    public void PlayAction(AnimState state)
    {
        StartCoroutine(PlayActionRoutine(state));
    }

    IEnumerator PlayActionRoutine(AnimState state)
    {
        animator.SetInteger("actionState", (int)state);

        // wait ONE FRAME so Animator can transition
        yield return null;

        animator.SetBool("running", false);
        animator.SetBool("turning", false);

        animator.SetInteger("actionState", (int)AnimState.None);
    }

    public void ClearAction()
    {
        animator.SetInteger("actionState", (int)AnimState.None);
    }
}

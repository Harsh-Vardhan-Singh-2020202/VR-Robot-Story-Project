using UnityEngine;

public class Fading : MonoBehaviour
{
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FadeIn();
    }

    public void FadeIn()
    {
        animator.SetBool("fadedOut", false);
    }

    public void FadeOut()
    {
        animator.SetBool("fadedOut", true);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class RobotSequenceRunner : MonoBehaviour
{
    public List<RobotSequenceStep> sequence = new List<RobotSequenceStep>();

    [Header("References")]
    public Navigator navigator;
    public RobotAnimatorController animController;
    public AudioSource audioSource;

    int currentIndex = 0;
    bool waitingForMovement = false;
    bool isPaused = false;

    Coroutine audioLoopCoroutine;

    void Start()
    {
        StartCoroutine(RunSequence());
    }

    public void Resume()
    {
        isPaused = false;
        Debug.Log("Sequence resumed!");
    }

    IEnumerator RunSequence()
    {
        while (currentIndex < sequence.Count)
        {
            RobotSequenceStep step = sequence[currentIndex];

            Debug.Log(step.description);

            // Play audio if assigned
            if (step.audioClip != null)
            {
                // Stop any looping audio coroutine
                if (audioLoopCoroutine != null)
                {
                    StopCoroutine(audioLoopCoroutine);
                    audioLoopCoroutine = null;
                }

                if (step.repeatAudio)
                {
                    // Start looping audio
                    audioLoopCoroutine = StartCoroutine(LoopAudio(step.audioClip));
                }
                else
                {
                    // Play once
                    audioSource.PlayOneShot(step.audioClip);
                }
            }
            if (step.stepType == RobotSequenceStep.StepType.Movement)
            {
                waitingForMovement = true;
                navigator.StartMovingTo(step.target, step.movementDuration);

                // wait till navigator clears target
                while (waitingForMovement)
                    yield return null;
            }
            else if (step.stepType == RobotSequenceStep.StepType.Animation)
            {
                // stop movement
                navigator.agent.ResetPath();

                animController.PlayAction(step.animation);
                yield return new WaitForSeconds(step.animationDuration);
                animController.ClearAction();
            }
            else if (step.stepType == RobotSequenceStep.StepType.Pause)
            {
                Debug.Log(step.pauseMessage);
                isPaused = true;

                // Pause timelines
                foreach (var timeline in step.timelinesToPause)
                {
                    if (timeline != null)
                    {
                        timeline.Pause();
                    }
                }

                // Wait until Resume() is called
                while (isPaused)
                    yield return null;

                // Resume timelines
                foreach (var timeline in step.timelinesToPause)
                {
                    if (timeline != null)
                    {
                        timeline.Resume();
                    }
                }
            }

            currentIndex++;
        }
    }

    IEnumerator LoopAudio(AudioClip clip)
    {
        while (true)
        {
            audioSource.PlayOneShot(clip);
            yield return new WaitForSeconds(clip.length);
        }
    }

    // called by Navigator when destination reached
    public void OnDestinationReached()
    {
        waitingForMovement = false;
    }
}
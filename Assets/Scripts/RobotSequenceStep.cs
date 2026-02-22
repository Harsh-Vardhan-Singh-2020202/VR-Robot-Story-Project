using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RobotSequenceStep
{
    public enum StepType
    {
        Movement,
        Animation,
        Pause
    }

    [TextArea(1, 3)]
    public string description;

    public StepType stepType;

    // ===== Movement =====
    public Transform target;
    public float movementDuration = 2f;

    // ===== Animation =====
    public RobotAnimatorController.AnimState animation;
    public float animationDuration = 2f;

    // ===== Audio (optional for any step) =====
    public AudioClip audioClip;
    public bool repeatAudio = false;

    // ===== Pause =====
    public string pauseMessage = "Paused - waiting for resume";
    public List<UnityEngine.Playables.PlayableDirector> timelinesToPause = new List<UnityEngine.Playables.PlayableDirector>();  // ADD THIS
}
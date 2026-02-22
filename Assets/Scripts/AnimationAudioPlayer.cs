using UnityEngine;

public class AnimationAudioPlayer : MonoBehaviour
{
    public AudioSource audioSource;

    void Start()
    {
        if (!audioSource)
            audioSource = GetComponent<AudioSource>();
    }

    // Call from Animation Event - drag AudioClip into the event's Object field
    public void PlaySound(AudioClip clip)
    {
        if (audioSource && clip)
            audioSource.PlayOneShot(clip);
    }

    // Alternative: Play the AudioSource's assigned clip
    public void PlayAssignedClip()
    {
        if (audioSource && audioSource.clip)
            audioSource.Play();
    }

    // Play with volume control
    public void PlaySoundWithVolume(AudioClip clip)
    {
        if (audioSource && clip)
            audioSource.PlayOneShot(clip, 1f);
    }
}
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light flickerLight;
    public AudioSource audioSource;
    public AudioClip flickerClip;

    public float minIntensity = 0.8f;
    public float maxIntensity = 2.5f;
    public float flickerSpeed = 15f;

    void Update()
    {
        if (!flickerLight)
            return;

        // Random flicker
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        flickerLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);

        // Optional subtle flicker sound
        if (audioSource && flickerClip && !audioSource.isPlaying)
        {
            audioSource.clip = flickerClip;
            audioSource.loop = true;
            audioSource.Play();
        }
    }
}
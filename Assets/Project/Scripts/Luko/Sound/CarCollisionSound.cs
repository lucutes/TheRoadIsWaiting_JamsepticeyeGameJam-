using UnityEngine;

public class CarCollisionSound : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;       // Assign your car's AudioSource here
    public AudioClip collisionClip;       // Assign your crash sound
    [Range(0f, 1f)]
    public float volume = 0.7f;           // Default volume
    public float minImpactForce = 2f;     // How strong collision must be to make a sound

    void OnCollisionEnter(Collision collision)
    {
        // Calculate collision force
        float impactForce = collision.relativeVelocity.magnitude;

        // Only play sound if impact is strong enough
        if (impactForce > minImpactForce)
        {
            if (audioSource != null && collisionClip != null)
            {
                // Optional: volume scales with impact strength
                float scaledVolume = Mathf.Clamp01(impactForce / 10f) * volume;
                audioSource.PlayOneShot(collisionClip, scaledVolume);
            }
        }
    }
}

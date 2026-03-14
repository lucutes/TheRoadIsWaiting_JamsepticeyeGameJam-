using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance; // singleton-style access

    [Header("Audio Sources")]
    public AudioSource uiAudioSource; // assign a dedicated UI audio source

    [Header("UI Sounds")]
    public AudioClip clickSound;
    public AudioClip errorSound;

    private void Awake()
    {
        // Singleton pattern (only one instance allowed)
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ✅ Call this for normal button clicks
    public void PlayClick()
    {
        if (uiAudioSource != null && clickSound != null)
            uiAudioSource.PlayOneShot(clickSound);
    }

    // 🚫 Call this for invalid actions
    public void PlayError()
    {
        if (uiAudioSource != null && errorSound != null)
            uiAudioSource.PlayOneShot(errorSound);
    }
}

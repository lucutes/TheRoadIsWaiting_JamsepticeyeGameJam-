using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneFadeTrigger : MonoBehaviour
{
    [Header("Fade Settings")]
    public CanvasGroup fadeCanvasGroup;    // Assign your fade panel here
    public float fadeDuration = 1.5f;
    public string nextSceneName;           // The scene to load next

    private bool isFading = false;

    private void OnTriggerEnter(Collider other)
    {
        // Make sure only the player car triggers it
        if (other.CompareTag("Player") && !isFading)
        {
            StartCoroutine(FadeAndSwitch());
        }
    }

    private IEnumerator FadeAndSwitch()
    {
        isFading = true;

        // Fade to black
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }

        // Load next scene
        SceneManager.LoadScene(nextSceneName);
    }
}

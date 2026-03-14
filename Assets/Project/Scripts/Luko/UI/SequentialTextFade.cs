using UnityEngine;
using TMPro; // for TextMeshPro
using UnityEngine.UI;
using System.Collections;

public class SequentialTextFade : MonoBehaviour
{
    [System.Serializable]
    public class FadeText
    {
        public Graphic textObject;      // Works for TMP_Text or UI.Text
        public float delayBeforeFade;   // Time before starting fade
        public float fadeDuration = 1f; // How long fade takes
    }

    [Header("Texts to Fade In")]
    public FadeText[] textsToFade;

    private void Start()
    {
        StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        foreach (var t in textsToFade)
        {
            yield return new WaitForSeconds(t.delayBeforeFade);
            StartCoroutine(FadeIn(t.textObject, t.fadeDuration));
        }
    }

    private IEnumerator FadeIn(Graphic text, float duration)
    {
        if (text == null) yield break;

        // Start transparent
        Color c = text.color;
        c.a = 0f;
        text.color = c;

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, time / duration);
            text.color = c;
            yield return null;
        }

        // Ensure final alpha is exactly 1
        c.a = 1f;
        text.color = c;
    }
}

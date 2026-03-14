using UnityEngine;

public class ExitOnEscape : MonoBehaviour
{
    [Header("Optional: delay before quitting (seconds)")]
    public float quitDelay = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Optional delay (e.g., for fade-out animation)
            if (quitDelay > 0f)
                Invoke(nameof(QuitGame), quitDelay);
            else
                QuitGame();
        }
    }

    private void QuitGame()
    {
        Debug.Log("Quitting game...");

#if UNITY_EDITOR
        // Stops play mode when testing in the Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Quits the built game
        Application.Quit();
#endif
    }
}

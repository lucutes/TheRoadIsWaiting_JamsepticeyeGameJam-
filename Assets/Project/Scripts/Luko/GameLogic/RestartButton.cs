using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    public CameraPathMover cameraMover;  // reference to your camera script

    public void RestartLevel()
    {
        // If no camera reference, fallback to normal restart
        if (cameraMover == null)
        {
            UIAudioManager.Instance?.PlayClick();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        // 🟠 Player hasn't started playing yet → play error sound only
        if (!cameraMover.hasPlayedOnce && Time.timeScale == 0f)
        {
            UIAudioManager.Instance?.PlayError();
            Debug.Log("Restart ignored: player hasn't started a game yet.");
            return;
        }

        // ✅ Valid restart (player is playing or already has played once)
        UIAudioManager.Instance?.PlayClick();

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}

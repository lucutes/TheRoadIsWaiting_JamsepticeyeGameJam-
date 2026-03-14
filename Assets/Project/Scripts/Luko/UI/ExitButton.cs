using UnityEngine;

public class ExitButton : MonoBehaviour
{
    // Called when the Exit button is clicked
    public void QuitGame()
    {
        Debug.Log("Exit button pressed.");

        // This works in a built game
        Application.Quit();

        // This line is just for testing inside the Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

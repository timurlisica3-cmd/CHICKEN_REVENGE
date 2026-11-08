using UnityEngine;

public class ExitScript : MonoBehaviour
{
    public void Exit()
    {
        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }
}

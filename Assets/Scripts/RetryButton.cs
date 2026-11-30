using UnityEngine;
using UnityEngine.SceneManagement;

public class RetryButton : MonoBehaviour
{
    public void Retry()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }

}
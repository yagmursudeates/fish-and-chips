using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void StartLevelOne()
    {
        SceneManager.LoadScene("Level_1");
        
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

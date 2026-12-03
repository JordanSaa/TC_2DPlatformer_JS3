using UnityEngine;
using UnityEngine.SceneManagement;

    public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // New game, so clear score, keys and sword from any previous run
        GameData.ResetData();
        SceneManager.LoadScene(1);

    }

    public void OpenSettings()
    {
        SceneManager.LoadScene(6);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
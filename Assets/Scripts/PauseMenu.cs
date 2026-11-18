using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject m_PauseMenu;
    public void Pause()
    {
        m_PauseMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void Home()
    {
        SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1;
    }

    public void Settings()
    {
        SceneManager.LoadScene("Settings");
        Time.timeScale = 1;
    }
    public void Resume()
    {
        m_PauseMenu.SetActive(false);
        Time.timeScale = 1;
    }
}

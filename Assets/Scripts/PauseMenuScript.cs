using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuScript : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;

    void Start()
    {
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
    }

    public void BindPauseMenuUI(GameObject menuUI)
    {
        pauseMenuUI = menuUI;
        pauseMenuUI.SetActive(false);
    }

    public void TogglePauseMenu()
    {
        if (pauseMenuUI == null)
        {
            Debug.LogWarning("Pause menu UI has not been assigned.", this);
            return;
        }

        pauseMenuUI.SetActive(!pauseMenuUI.activeSelf);
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
    }

    public void Restart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    
    public void Quit()
    {
        Application.Quit();
    }
}
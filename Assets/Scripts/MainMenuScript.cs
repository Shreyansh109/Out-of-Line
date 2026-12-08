using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class MainMenuScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        // Load the game scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void StartHost()
    {
        NetworkManager.Singleton.StartHost();
        //UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void StartClient()
    {
        NetworkManager.Singleton.StartClient();
        //UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class Main_Menu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
    public void ResetGame()
    {
        SceneManager.LoadScene(0);
    }

    // Quit the game
    public void QuitGame()
    {
        Debug.Log("Game Quit");

        Application.Quit();
    }
}

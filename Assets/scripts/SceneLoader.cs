using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{//opens setting menu
    public void OpenSettingsScene()
    {
        SceneManager.LoadScene("Settings");
    }
    // Returns to the main menu
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void BackToPlayGame()
    {
        SceneManager.LoadScene("PlayGame");
    }
    public void OpenCollectionRoom()
    {
        SceneManager.LoadScene("Collection room");
    }
    public void OpenCredits()
    {
        SceneManager.LoadScene("Credits");
    }
}
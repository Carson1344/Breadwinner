using UnityEngine;
using UnityEngine.SceneManagement;

public class TVInteractable : MonoBehaviour
{
    public string tvSceneName = "TVViewerScene";
    public static bool hasInteractedWithTV = false; // Static variable to track interaction
    public GameObject tvSS;
    public GameObject hud;
    public AudioSource gameMusic;

    // Detects mouse click on the TV GameObject
    private void OnMouseDown()
    {
        TriggerSceneChange();
    }

    // Detects player walking into the TV zone
    private void OnTriggerEnter(Collider other)
    {
        // Make sure your player object has the tag "Player"
        if (other.CompareTag("Player"))
        {
            hasInteractedWithTV = true; // Set the static variable to true
            TriggerSceneChange();
            
        }
    }

    private void TriggerSceneChange()
    {
       // SceneManager.LoadScene(tvSceneName);
       tvSS.SetActive(true); // Activate the TV screen GameObject
         hud.SetActive(false); // Deactivate the HUD GameObject
        Time.timeScale = 0f; // Pause the game
        gameMusic.Stop();
    }

    public void TUrnOffTv()
    {
        // SceneManager.LoadScene(tvSceneName);
        tvSS.SetActive(false); // Activate the TV screen GameObject
        hud.SetActive(true); // Deactivate the HUD GameObject
        Time.timeScale = 1f; // Resume the game
        gameMusic.Play();
    }
}

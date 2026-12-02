using UnityEngine;

public class Secret_coll : MonoBehaviour
{
    [Tooltip("Use a unique name for each collectible, e.g. CD, ND, BD")]
    public string collectibleID;

    private void Start()
    {
        // Optional: Hide the collectible if the player already found it in a previous session
        if (PlayerPrefs.GetInt("Collected_" + collectibleID, 0) == 1)
        {
        }

        if (SecretCollectible.collectedItems.Contains(collectibleID))
        {
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log($"{collectibleID} not found.");
        }



    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Save the unlocked state
            PlayerPrefs.SetInt("Collected_" + collectibleID, 1);
            PlayerPrefs.Save();
            SecretCollectible.collectedItems.Add(collectibleID);

            Debug.Log($"{collectibleID} has been collected");

            // Hide or destroy the collectible in the game scene
            gameObject.SetActive(false);
        }
    }
}
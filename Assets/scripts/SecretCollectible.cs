using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SecretCollectible : MonoBehaviour
{
    public static HashSet<string> collectedItems = new HashSet<string>();
    private static bool hasLoadedData = false;

    [System.Serializable]
    public class CollectibleSaveData
    {
        public List<string> savedIDs = new List<string>();
    }

    [System.Serializable]
    public struct RoomDisplay
    {
        public string collectibleID;
        public GameObject deactivatedArtObject;
    }

    [Header("Game Scene Pickup Settings")]
    public string collectibleID;

    [Header("Collectible Room Settings")]
    public RoomDisplay[] roomDisplays;

    // File path where the save file will live on the user's device
    private static string SavePath => Path.Combine(Application.persistentDataPath, "collectibles.json");

    private void Awake()
    {
        // Load saved data from disk once when the game first starts
        if (!hasLoadedData)
        {
            LoadCollectibles();
            hasLoadedData = true;
        }
    }

    private void Start()
    {
        // 1. In the Collectible Room: activate art for saved items
        if (roomDisplays != null && roomDisplays.Length > 0)
        {
            foreach (RoomDisplay item in roomDisplays)
            {
                if (item.deactivatedArtObject != null && collectedItems.Contains(item.collectibleID))
                {
                    item.deactivatedArtObject.SetActive(true);
                }
            }
        }
        // 2. In the Game Scene: hide collectible if already picked up and saved
        else if (!string.IsNullOrEmpty(collectibleID))
        {
            if (collectedItems.Contains(collectibleID))
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !string.IsNullOrEmpty(collectibleID))
        {
            // Only save if this is a brand-new pickup
            if (collectedItems.Add(collectibleID))
            {
                SaveCollectibles();
            }
            gameObject.SetActive(false);
        }
    }

    public static void SaveCollectibles()
    {
        CollectibleSaveData data = new CollectibleSaveData();
        // Convert HashSet to List so JsonUtility can serialize it
        data.savedIDs = new List<string>(collectedItems);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log("Collectibles saved to: " + SavePath);
    }

    public static void LoadCollectibles()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            CollectibleSaveData data = JsonUtility.FromJson<CollectibleSaveData>(json);

            if (data != null && data.savedIDs != null)
            {
                collectedItems = new HashSet<string>(data.savedIDs);
            }
        }
    }

    // Optional: Call this from a UI "Reset Progress" button if you want to test from scratch
    public static void ResetSaveData()
    {
        collectedItems.Clear();
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
        }
        Debug.Log("Collectible save data cleared.");
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Load UI")]
    public GameObject loadGamePanel;
    public Button slot1Button;
    public TextMeshProUGUI slot1Text;

    public GameObject deleteSlot1Button; // assign in Inspector

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 1f;

        UpdateLoadButtons();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Robot Customization"); // Your first level
    }

    public void LoadGame()
{
    loadGamePanel.SetActive(true); // Show your load game UI
    UpdateLoadButtons();        // 🔁 Refresh the slot text + enable button
    loadGamePanel.SetActive(true);

    // Load from save slot 1 by default
    int slot = 1;
    SaveData data = SaveSystem.LoadGame(slot);

    if (data != null)
    {
        Debug.Log($"🔁 Loading saved level: {data.levelIndex} from Slot {slot}");
        SceneManager.LoadScene(data.levelIndex);
    }
    else
    {
        Debug.LogWarning("⚠ No save found in Slot 1. Let the player choose or start new.");
        // Optionally keep the panel open and let the player choose a new game
    }
}
public void LoadSlot0()
    {
        LoadSlot(0);
    }
   public void LoadSlot(int slot)
    {
        SaveData data = SaveSystem.LoadGame(slot);
        if (data != null)
        {
            Debug.Log($"🔁 Loading slot {slot}: Level {data.levelIndex}");
            SceneManager.LoadScene(data.levelIndex);
        }
        else
        {
            Debug.LogWarning($"⚠️ No save found in slot {slot}.");
        }
    }

    public void HideLoadPanel()
{
    loadGamePanel.SetActive(false);
}

    public void ContinueFromCheckpoint()
    {
        int checkpointIndex = PlayerPrefs.GetInt("CheckpointLevel", 1); // Fallback to Level 1
        SceneManager.LoadScene(checkpointIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    private void UpdateLoadButtons()
    {
        UpdateSlotUI(0, slot1Button, slot1Text, deleteSlot1Button);
    }

    public void DeleteSlot(int slot)
{
    string path = Application.persistentDataPath + $"/save_{slot}.json";
    
    if (System.IO.File.Exists(path))
    {
        System.IO.File.Delete(path);
        Debug.Log($"🗑️ Deleted save file for slot {slot}");
    }
    else
    {
        Debug.LogWarning($"⚠️ No save file found to delete for slot {slot}");
    }

    UpdateLoadButtons(); // 🔄 Refresh UI after deletion
}

    private void UpdateSlotUI(int slot, Button button, TextMeshProUGUI label, GameObject deleteButton)
{
    if (SaveSystem.HasSave(slot))
    {
        SaveData data = SaveSystem.LoadGame(slot);

        label.text = $"Slot {slot + 1}\nLevel {data.levelIndex}\n{data.dateTime}";
        button.interactable = true;
        deleteButton.SetActive(true);

        Debug.Log($"✅ Save found for Slot {slot}. Button activated.");
    }
    else
    {
        label.text = "Empty Slot";
        button.interactable = false;
        deleteButton.SetActive(false);

        Debug.Log($"🟥 No save found for Slot {slot}. Button disabled.");
    }
}
}
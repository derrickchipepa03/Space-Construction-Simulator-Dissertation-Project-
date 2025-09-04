using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteUI : MonoBehaviour
{
    [Header("Victory UI")]
    public GameObject levelCompletePanel;

    private void Start()
    {
        // Only disable if this is a separate panel object
        if (levelCompletePanel != null && levelCompletePanel != gameObject)
        {
            levelCompletePanel.SetActive(false);
        }
    }

    public void ShowLevelCompleteUI()
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            // Optionally pause the game: Time.timeScale = 0f;
        }
    }

   public void SaveAndExit(int slot = 1)
{
    int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;

    if (nextLevel < SceneManager.sceneCountInBuildSettings)
    {
        Debug.Log($"🚀 Saving next level ({nextLevel}) to slot {slot}");
        SaveSystem.SaveGame(slot, nextLevel);
    }
    else
    {
        Debug.Log("✅ Last level reached. Saving not needed.");
    }

    Time.timeScale = 1f;
    SceneManager.LoadScene("Main Menu");
}

    public void SaveAndContinue(int slot = 1)
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SaveSystem.SaveGame(slot, nextIndex);

        Time.timeScale = 1f;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            Debug.Log("✅ All levels completed. Returning to main menu.");
            SceneManager.LoadScene("Main Menu");
        }
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SaveProgress(int levelIndex)
    {
        PlayerPrefs.SetInt("CheckpointLevel", levelIndex);
        PlayerPrefs.Save();
        Debug.Log("📌 Progress saved at level: " + levelIndex);
    }
}
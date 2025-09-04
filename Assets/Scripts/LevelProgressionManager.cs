using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelProgressionManager : MonoBehaviour
{
    public static LevelProgressionManager Instance;

    [Header("UI")]
    public GameObject levelCompletePanel;

    private BlueprintStructure[] structures;
    private BlueprintSlot[] slots;

    private bool levelCompleted = false;
    private bool enableFloatingBlueprints = false;
    private bool enableFailOnIncorrectPlacement = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        // Enable advanced mechanics for Level 3 only
        if (sceneName == "Level 3")
        {
            enableFloatingBlueprints = true;
            enableFailOnIncorrectPlacement = true;
        }

        structures = FindObjectsOfType<BlueprintStructure>();
        slots = FindObjectsOfType<BlueprintSlot>();

        if (enableFloatingBlueprints)
        {
            foreach (var blueprint in structures)
            {
                if (blueprint.GetComponent<FloatingBlueprint>() == null)
                {
                    blueprint.gameObject.AddComponent<FloatingBlueprint>();
                }
            }
        }

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        Debug.Log($"🧠 Initialized LevelProgressionManager:");
        Debug.Log($"🔹 Found {structures.Length} BlueprintStructures");
        Debug.Log($"🔹 Found {slots.Length} BlueprintSlots");
        Debug.Log($"🔹 Floating Blueprints: {enableFloatingBlueprints}");
    }

    private bool AreAllBlueprintsComplete()
    {
        foreach (var structure in structures)
        {
            if (!structure.IsCompleted())
            {
                Debug.LogWarning($"❌ Structure not complete: {structure.name}");
                return false;
            }
        }

        foreach (var slot in slots)
        {
            if (!slot.isCompleted)
            {
                Debug.LogWarning($"❌ Slot not complete: {slot.name}");
                return false;
            }
        }

        return true;
    }

    private void Update()
    {
        if (!levelCompleted && AreAllBlueprintsComplete())
        {
            CompleteLevel();
        }
    }

    public void StructurePlaced()
    {
        Debug.Log("📦 StructurePlaced() called — rechecking completion...");

        if (!levelCompleted && AreAllBlueprintsComplete())
        {
            Debug.Log("✅ All blueprint structures and slots are placed!");
            Debug.Log("🎯 Triggering victory: Showing Level Complete panel...");
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        levelCompleted = true;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Debug.Log("🎉 Level Complete panel shown!");
        }
        else
        {
            Debug.LogWarning("⚠ levelCompletePanel is NULL! Assign it in the inspector.");
        }

        Invoke(nameof(LoadNextLevel), 3f);
    }

    private void LoadNextLevel()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.Log("🏁 All levels completed. Returning to main menu.");
            SceneManager.LoadScene("Main Menu");
        }
    }

    public bool ShouldFailOnIncorrectPlacement()
    {
        return enableFailOnIncorrectPlacement;
    }
}
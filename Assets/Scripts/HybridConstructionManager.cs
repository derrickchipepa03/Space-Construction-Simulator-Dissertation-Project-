using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HybridConstructionManager : MonoBehaviour
{
    private BlueprintStructure[] allBlueprints;
    public GameObject levelCompletePanel;
    private bool levelCompleted = false;

    private void Start()
    {
        StartCoroutine(InitializeAfterDelay());
    }

    private IEnumerator InitializeAfterDelay()
    {
        yield return new WaitForEndOfFrame(); // let all dynamic spawns finish

        var allFound = FindObjectsOfType<BlueprintStructure>();

        allBlueprints = System.Array.FindAll(allFound, bp =>
        {
            // ✅ 1. It must exist in a valid scene (not prefab clone)
            if (!bp.gameObject.scene.IsValid()) return false;

            // ✅ 2. It must belong to the active scene (not additive)
            if (bp.gameObject.scene != SceneManager.GetActiveScene()) return false;

            // ✅ 3. It must not be under a runtime-spawned root object
            var root = bp.transform.root.gameObject;

            // Filter out objects under known runtime systems
            if (root.GetComponent<RoboticArm>() != null) return false;
            if (root.GetComponent<ConveyorSpawner>() != null) return false;
            if (root.name.Contains("RoboticArmSystem")) return false;
            if (root.name.Contains("Generated") || root.tag == "Generated") return false;

            return true;
        });

        Debug.Log($"📦 Tracking {allBlueprints.Length} scene-placed blueprints only.");

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    private void Update()
    {
        if (levelCompleted || allBlueprints == null) return;

        if (AllBlueprintsCompleted())
        {
            levelCompleted = true;
            Debug.Log("🎉 All blueprints placed! LEVEL COMPLETE!");

            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }

            Time.timeScale = 0f; // optional pause
        }
    }

    private bool AllBlueprintsCompleted()
    {
        foreach (var bp in allBlueprints)
        {
            if (!bp.IsCompleted())
                return false;
        }
        return true;
    }
}
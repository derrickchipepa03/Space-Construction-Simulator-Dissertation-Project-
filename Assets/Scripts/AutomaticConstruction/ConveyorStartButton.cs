using UnityEngine;

public class ConveyorStartButton : MonoBehaviour
{
    public StartSequence startSequence; // Reference to your spawner system
    private bool hasBeenPressed = false;

    private void OnMouseDown()
    {
        if (!hasBeenPressed && startSequence != null)
        {
            startSequence.BeginSequence(); // 🚀 Start item spawning
            hasBeenPressed = true;

            Debug.Log("🛞 Conveyor system activated.");

            // ✅ Notify the tutorial manager to progress
            FindObjectOfType<TutorialManager>().OnConstructionButtonPressed();
        }
    }
}
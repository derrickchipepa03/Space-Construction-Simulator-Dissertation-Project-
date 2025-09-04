using UnityEngine;

public class StartButtonTrigger : MonoBehaviour
{
    private bool hasBeenPressed = false;

    private void OnMouseDown()
    {
        if (!hasBeenPressed && GameManager.Instance != null)
        {
            GameManager.Instance.StartGame(); // ✅ Start timer like before
            hasBeenPressed = true;

            Debug.Log("🟢 Start Button Pressed — Game Started!");
        }
    }
}
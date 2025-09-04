using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BlueprintProgressUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider progressBar;
    public TextMeshProUGUI progressText;

    [Header("Animation Settings")]
    public float fillSpeed = 4f;

    private float targetValue = 0f;

    private void Start()
    {
        // Ensure slider starts from zero
        if (progressBar != null)
        {
            progressBar.minValue = 0f;
            progressBar.maxValue = 1f;
            progressBar.value = 0f;
        }

        targetValue = 0f;
    }

    public void UpdateProgress(int placed, int total)
    {
        if (total <= 0)
        {
            Debug.LogWarning("🚫 Total blueprints is zero or negative!");
            return;
        }

        // Clamp and calculate target value
        targetValue = Mathf.Clamp01((float)placed / (float)total);

        Debug.Log($"🔢 Progress updated: {placed}/{total} = {targetValue}");

        if (progressText != null)
            progressText.text = $"{placed} / {total}";
    }

    private void Update()
    {
        if (progressBar == null) return;

        // Smooth fill animation
        progressBar.value = Mathf.Lerp(progressBar.value, targetValue, Time.deltaTime * fillSpeed);

        // Snap to full if very close
        if (Mathf.Abs(progressBar.value - targetValue) < 0.01f)
        {
            progressBar.value = targetValue;
        }

        // Optional: log every frame (comment out if not needed)
        // Debug.Log($"📊 Slider Value: {progressBar.value} / Target: {targetValue}");
    }
}
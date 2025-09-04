using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class TimerManager : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public float simulationDuration = 300f;
    private float timeLeft;
    private bool isRunning = false;

    [Header("UI Panels")]
    public GameObject timesUpPanel; // Assign in Inspector
    public CanvasGroup timesUpCanvasGroup; // Optional for fade

    private void Start()
    {
        timeLeft = simulationDuration;
        UpdateTimerDisplay();

        if (timesUpPanel != null)
            timesUpPanel.SetActive(false);

        if (timesUpCanvasGroup != null)
            timesUpCanvasGroup.alpha = 0;
    }

    public void StartTimer()
    {
        if (!isRunning)
        {
            isRunning = true;
            StartCoroutine(TimerCountdown());
        }
    }

    private IEnumerator TimerCountdown()
    {
        while (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            UpdateTimerDisplay();
            yield return null;
        }

        isRunning = false;
        CompleteSimulation();
    }

    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timeLeft / 60);
        int seconds = Mathf.FloorToInt(timeLeft % 60);
        timerText.text = $"{minutes:D2}:{seconds:D2}";
    }

    private void CompleteSimulation()
    {
        Debug.Log("⏰ Time's up!");

        if (timesUpPanel != null)
        {
            timesUpPanel.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            Time.timeScale = 0f; // ✅ Pause the game

            // ✅ Fade in panel if CanvasGroup is assigned
            if (timesUpCanvasGroup != null)
                StartCoroutine(FadeInPanel(timesUpCanvasGroup, 0.5f));
        }
    }

    private IEnumerator FadeInPanel(CanvasGroup canvasGroup, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    // 🔁 Retry the same level
    public void RetryLevel()
    {
        Time.timeScale = 1f;

        // ✅ Auto-reset UI before loading
        if (timesUpPanel != null)
            timesUpPanel.SetActive(false);
        if (timesUpCanvasGroup != null)
            timesUpCanvasGroup.alpha = 0f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 🏠 Return to main menu
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        if (timesUpPanel != null)
            timesUpPanel.SetActive(false);
        if (timesUpCanvasGroup != null)
            timesUpCanvasGroup.alpha = 0f;

        SceneManager.LoadScene("MainMenu");
    }
}
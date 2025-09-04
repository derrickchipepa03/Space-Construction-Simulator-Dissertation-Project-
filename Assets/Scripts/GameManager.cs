using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    public Button startButton;
    public TextMeshProUGUI blueprintProgressText;

    [Header("Times Up Settings")]
    public GameObject timesUpPanel;
    public CanvasGroup timesUpCanvasGroup;

    [Header("Failure Tracking")]
    public GameObject failPanel;
    public int maxFails = 3;
    public float failScreenDelay = 1.5f;

    private int currentFails = 0;
    private float timer;
    private bool isGameActive = false;
    private bool activationTriggered = false;
    private bool levelCompleted = false;
    private bool quizCompleted = false;

    public float gameDuration = 100f;
    public BlueprintProgressUI progressUI;
    private List<BlueprintStructure> sceneBlueprints = new();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        gameOverPanel?.SetActive(false);
        victoryPanel?.SetActive(false);
        if (IsLevel3()) failPanel?.SetActive(false);
        timesUpPanel?.SetActive(false);
        if (timesUpCanvasGroup != null) timesUpCanvasGroup.alpha = 0;

        timer = gameDuration;

        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        CacheSceneBlueprints();
    }

    private void CacheSceneBlueprints()
    {
        sceneBlueprints.Clear();
        foreach (var bp in FindObjectsOfType<BlueprintStructure>())
        {
            if (bp.isSceneBlueprint)
                sceneBlueprints.Add(bp);
        }
    }

    private void Update()
    {
        if (!isGameActive) return;

        timer -= Time.deltaTime;
        UpdateTimerUI();

        if (timer <= 0)
            EndGame(false);
    }

    public void StartGame()
    {
        isGameActive = true;
        timer = gameDuration;
        startButton?.gameObject.SetActive(false);
        timerText?.gameObject.SetActive(true);
        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void CheckCompletion()
    {
        int placed = 0;
        foreach (var bp in sceneBlueprints)
        {
            if (bp.IsCompleted())
                placed++;
        }

        blueprintProgressText.text = $"Blueprint Progress: {placed} / {sceneBlueprints.Count}";
        progressUI?.UpdateProgress(placed, sceneBlueprints.Count);

        if (placed == sceneBlueprints.Count && !activationTriggered)
        {
            Debug.Log("✅ All blueprints placed – triggering activation effects");
            activationTriggered = true;

            StartCoroutine(TriggerAllBlueprintEffects());
        }
    }

    public void OnQuizCompleted()
    {
        quizCompleted = true;
        Debug.Log("✅ Quiz marked complete");

        if (IsLevel1())
            CheckCompletion();
    }

    private void TriggerVictoryCheck()
    {
        if (activationTriggered) return;
        activationTriggered = true;

        if (IsLevel1() && !quizCompleted)
        {
            Debug.Log("🧠 Waiting for quiz before activating win");
            activationTriggered = false; // allow retry once quiz completes
            return;
        }

        StartCoroutine(ActivateAllBlueprintsThenWin(sceneBlueprints.ToArray()));
    }

    private IEnumerator ActivateAllBlueprintsThenWin(BlueprintStructure[] blueprints)
    {
        HashSet<Transform> activatedParents = new HashSet<Transform>();

        foreach (var bp in blueprints)
        {
            if (!bp.IsCompleted()) continue;

            Transform parent = bp.transform.parent;
            if (parent != null && !activatedParents.Contains(parent))
            {
                activatedParents.Add(parent);
                Debug.Log($"🚀 Activating blueprint group: {parent.name}");
                bp.StartCoroutine(bp.ActivateEffect());
            }
        }

        yield return new WaitForSeconds(2f);
        EndGame(true);
    }

    private IEnumerator TriggerAllBlueprintEffects()
    {
        var completed = sceneBlueprints.FindAll(bp => bp != null && bp.IsCompleted());
        if (completed.Count == 0) yield break;

        Debug.Log($"🎬 Activating effects for {completed.Count} completed blueprints");

        Vector3[] start = new Vector3[completed.Count];
        Vector3[] mid = new Vector3[completed.Count];
        Vector3[] end = new Vector3[completed.Count];
        Renderer[] renderers = new Renderer[completed.Count];
        Color[] originalColors = new Color[completed.Count];

        float riseDuration = 0.6f;
        float bobHeight = 0.3f;
        float bobDuration = 0.5f;
        float flashDuration = 0.1f;
        int flashCount = 3;
        Color flashColor = Color.cyan;
        Color finalColor = new Color(0.6f, 0.4f, 0.2f);

        for (int i = 0; i < completed.Count; i++)
        {
            start[i] = completed[i].transform.position;
            mid[i] = start[i] + Vector3.up * 2f;
            end[i] = mid[i] + Vector3.up * bobHeight;

            renderers[i] = completed[i].GetRenderer();
            originalColors[i] = completed[i].GetOriginalColor();
        }

        foreach (var rend in renderers)
            if (rend != null) rend.material.color = Color.white;
        yield return new WaitForSeconds(0.15f);

        for (int i = 0; i < renderers.Length; i++)
            if (renderers[i] != null) renderers[i].material.color = originalColors[i];
        yield return new WaitForSeconds(0.1f);

        float elapsed = 0f;
        while (elapsed < riseDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / riseDuration);
            for (int i = 0; i < completed.Count; i++)
                completed[i].transform.position = Vector3.Lerp(start[i], mid[i], t);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < bobDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Sin((elapsed / bobDuration) * Mathf.PI);
            for (int i = 0; i < completed.Count; i++)
                completed[i].transform.position = Vector3.Lerp(mid[i], end[i], t);
            yield return null;
        }

        for (int f = 0; f < flashCount; f++)
        {
            foreach (var rend in renderers)
                if (rend != null) rend.material.color = Color.white;
            yield return new WaitForSeconds(flashDuration);

            foreach (var rend in renderers)
                if (rend != null) rend.material.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
        }

        for (int i = 0; i < completed.Count; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].material.color = finalColor;
                completed[i].UpdateOriginalColor(finalColor);
            }
        }

        yield return new WaitForSeconds(1f);

        if (!IsLevel1() || (IsLevel1() && quizCompleted))
            EndGame(true);
        else
            Debug.Log("🧠 Waiting for quiz to finish (Level 1) before triggering win");
    }

    private void EndGame(bool success)
    {
        if (levelCompleted) return;
        levelCompleted = true;
        isGameActive = false;

        if (success)
        {
            Debug.Log("🎉 Ending game with success. Showing victory.");
            ShowVictory();
        }
        else if (timer <= 0 && IsLevel3())
        {
            StartCoroutine(TriggerFailWithDelay(failScreenDelay));
        }
    }

    public void ShowVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Debug.LogWarning("⚠️ No Victory Panel assigned!");
        }

        StartCoroutine(LoadNextLevelAfterDelay(5f));
    }

    private IEnumerator LoadNextLevelAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        LoadNextLevel();
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void LoadNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void RegisterBlueprintFail()
    {
        currentFails++;
        Debug.Log($"❌ Blueprint fail registered! Total: {currentFails} / {maxFails}");

        if (currentFails >= maxFails && IsLevel3())
        {
            Debug.Log("🔴 Max blueprint fails reached. Triggering fail panel.");
            StartCoroutine(TriggerFailWithDelay(failScreenDelay));
        }
    }

    private IEnumerator TriggerFailWithDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        failPanel?.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }

    private bool IsLevel1() => SceneManager.GetActiveScene().buildIndex == 2;
    private bool IsLevel3() => SceneManager.GetActiveScene().buildIndex == 4;
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    [System.Serializable]
    public class TutorialStep
    {
        public string message;
        public Sprite robotImage;
        public StepType stepType;
    }

    public enum StepType
    {
        WaitForNextButton,
        PressWASD,
        LookAround,
        PressE,
        PressIToOpenInventory,
        DragToHotbarThenCloseInventory,
        PressLeftClickToEquip,
        LeftClickToPlace,
        PressStartConstructionButton // 👈 Added for Level 2
    }

    public TutorialStep[] steps;
    public Image robotImageUI;
    public TextMeshProUGUI tutorialText;
    public GameObject tutorialPanel;
    public Button nextButton;
    public CanvasGroup fadeGroup;

    public PlayerMovement playerMovement;

    private int currentStep = 0;
    private bool waitingForPlayerAction = false;
    private bool tutorialFinished = false;

    // Input tracking
    private bool pressedW, pressedA, pressedS, pressedD;
    private bool movedMouse;
    private bool pressedE;
    private bool pressedIOnce;
    private bool hotbarDragCompleted;
    private bool itemEquipped;
    private bool itemPlaced;
    private bool constructionStarted;

    private void Start()
    {
        nextButton.onClick.AddListener(NextStep);
        StartCoroutine(FadeInAndShowStep(currentStep));
    }

    private void Update()
    {
        if (tutorialFinished || !waitingForPlayerAction) return;

        TutorialStep step = steps[currentStep];

        switch (step.stepType)
        {
            case StepType.PressWASD:
                if (Input.GetKeyDown(KeyCode.W)) pressedW = true;
                if (Input.GetKeyDown(KeyCode.A)) pressedA = true;
                if (Input.GetKeyDown(KeyCode.S)) pressedS = true;
                if (Input.GetKeyDown(KeyCode.D)) pressedD = true;
                if (pressedW && pressedA && pressedS && pressedD)
                    StartCoroutine(FadeOutBeforeNext());
                break;

            case StepType.LookAround:
                if (Mathf.Abs(Input.GetAxis("Mouse X")) > 0.1f || Mathf.Abs(Input.GetAxis("Mouse Y")) > 0.1f)
                    StartCoroutine(FadeOutBeforeNext());
                break;

            case StepType.PressE:
                if (Input.GetKeyDown(KeyCode.E))
                    StartCoroutine(FadeOutBeforeNext());
                break;

            case StepType.PressIToOpenInventory:
                if (Input.GetKeyDown(KeyCode.I))
                {
                    pressedIOnce = true;
                    Debug.Log("✅ Inventory opened.");
                    StartCoroutine(FadeOutBeforeNext());
                }
                break;

            case StepType.DragToHotbarThenCloseInventory:
                if (Input.GetMouseButtonDown(0)) hotbarDragCompleted = true;
                if (hotbarDragCompleted && Input.GetKeyDown(KeyCode.I))
                {
                    Debug.Log("✅ Dragged item & closed inventory.");
                    StartCoroutine(FadeOutBeforeNext());
                }
                break;

            case StepType.PressLeftClickToEquip:
                if (itemEquipped)
                {
                    itemEquipped = false;
                    StartCoroutine(FadeOutBeforeNext());
                }
                break;

            case StepType.LeftClickToPlace:
                if (itemPlaced)
                {
                    itemPlaced = false;
                    StartCoroutine(FadeOutBeforeNext());
                }
                break;

            case StepType.PressStartConstructionButton:
                if (constructionStarted)
                {
                    constructionStarted = false;
                    StartCoroutine(FadeOutBeforeNext());
                }
                break;
        }
    }

    void ShowStep(int index)
    {
        if (index >= steps.Length)
        {
            EndTutorial();
            return;
        }

        TutorialStep step = steps[index];

        tutorialText.text = step.message;
        if (robotImageUI != null && step.robotImage != null)
            robotImageUI.sprite = step.robotImage;

        tutorialPanel.SetActive(true);

        // Reset all tracking booleans
        pressedW = pressedA = pressedS = pressedD = false;
        movedMouse = false;
        pressedE = false;
        pressedIOnce = false;
        hotbarDragCompleted = false;
        itemEquipped = false;
        itemPlaced = false;
        constructionStarted = false;

        if (step.stepType == StepType.WaitForNextButton)
        {
            EnableUI();
            nextButton.gameObject.SetActive(true);
            waitingForPlayerAction = false;
        }
        else
        {
            EnableGameplay();
            nextButton.gameObject.SetActive(false);
            waitingForPlayerAction = true;
        }
    }

    void NextStep()
    {
        StartCoroutine(FadeOutBeforeNext());
    }

    IEnumerator FadeOutBeforeNext()
    {
        yield return FadeOut();
        currentStep++;
        StartCoroutine(FadeInAndShowStep(currentStep));
    }

    IEnumerator FadeInAndShowStep(int index)
    {
        yield return FadeIn();
        ShowStep(index);
    }

    void EndTutorial()
    {
        tutorialFinished = true;
        tutorialPanel.SetActive(false);
        EnableGameplay();
    }

    void EnableGameplay()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (playerMovement != null)
            playerMovement.enabled = true;
    }

    void EnableUI()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (playerMovement != null)
            playerMovement.enabled = false;
    }

    // 👇 These are called externally by other scripts or UI
    public void NotifyItemPlaced() => itemPlaced = true;
    public void NotifyItemEquipped() => itemEquipped = true;
    public void OnConstructionButtonPressed() => constructionStarted = true;

    // --- UI Fade ---
    IEnumerator FadeIn()
    {
        if (fadeGroup == null) yield break;

        fadeGroup.alpha = 0;
        fadeGroup.gameObject.SetActive(true);
        while (fadeGroup.alpha < 1f)
        {
            fadeGroup.alpha += Time.deltaTime * 2f;
            yield return null;
        }

        fadeGroup.alpha = 1f;
    }

    IEnumerator FadeOut()
    {
        if (fadeGroup == null) yield break;

        while (fadeGroup.alpha > 0f)
        {
            fadeGroup.alpha -= Time.deltaTime * 2f;
            yield return null;
        }

        fadeGroup.alpha = 0f;
    }
}
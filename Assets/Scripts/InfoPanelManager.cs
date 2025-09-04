using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class InfoPanelManager : MonoBehaviour
{
    [Header("Video Components")]
    public UnityEngine.Video.VideoPlayer videoPlayer;
    public GameObject videoScreen;
    public Material videoMaterial;
    public Material quizMaterial;

    [Header("Quiz Components")]
    public GameObject quizCanvas;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI answerAText;
    public TextMeshProUGUI answerBText;
    public TextMeshProUGUI answerCText;
    public AnswerButton answerAButton;
    public AnswerButton answerBButton;
    public AnswerButton answerCButton;

    [Header("Button Feedback")]
    public Material correctMaterial;
    public Material wrongMaterial;
    private Material defaultButtonMaterial;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    private AudioSource audioSource;

    [Header("Level Completion")]
    public bool blueprintCompleted = false;
    private int currentQuestionIndex = 0;
    private int correctAnswers = 0;
    private int totalQuestions = 5;

    private string[] questions = new string[]
    {
        "Why do astronauts need robotic arms for construction?",
        "What is a major challenge in microgravity?",
        "Why must parts be connected carefully during assembly?",
        "What environmental hazard would affect Mars construction?",
        "Why are modular designs important in space construction?"
    };

    private string[,] answers = new string[,]
    {
        { "Move heavy parts easily", "Cook food faster", "Navigate Mars faster" },
        { "Falling down", "Parts floating away", "Robots overheating" },
        { "To save fuel", "To avoid module failure", "To impress aliens" },
        { "Dust storms", "Acid rain", "Volcanoes" },
        { "They look nice", "They are easy to replace", "They glow in the dark" }
    };

    private int[] correctOption = { 0, 1, 1, 0, 1 };

    private void Start()
    {
        quizCanvas.SetActive(false);
        videoPlayer.loopPointReached += OnVideoFinished;
        audioSource = GetComponent<AudioSource>();

        answerAButton.Setup(this, 0);
        answerBButton.Setup(this, 1);
        answerCButton.Setup(this, 2);

        if (answerAButton != null)
        {
            Renderer renderer = answerAButton.GetComponent<Renderer>();
            if (renderer != null)
                defaultButtonMaterial = renderer.material;
        }
    }

    private void OnVideoFinished(UnityEngine.Video.VideoPlayer vp)
    {
        Debug.Log("🎥 Video finished!");
        MeshRenderer meshRenderer = videoScreen.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.material = quizMaterial;
            Debug.Log("🎨 Material swapped to Quiz Material!");
        }
        else
        {
            Debug.LogError("❌ MeshRenderer missing on videoScreen!");
        }

        quizCanvas.SetActive(true);
        ShowCurrentQuestion();
    }

    private void ShowCurrentQuestion()
    {
        if (currentQuestionIndex < totalQuestions)
        {
            questionText.text = questions[currentQuestionIndex];
            answerAText.text = answers[currentQuestionIndex, 0];
            answerBText.text = answers[currentQuestionIndex, 1];
            answerCText.text = answers[currentQuestionIndex, 2];

            Debug.Log($"📖 Showing Question {currentQuestionIndex + 1}/{totalQuestions}");
        }
    }

    public void AnswerSelected(int selectedIndex, Renderer buttonRenderer)
    {
        Debug.Log($"🔘 Answer {selectedIndex} clicked");

        bool isCorrect = selectedIndex == correctOption[currentQuestionIndex];

        if (isCorrect)
        {
            Debug.Log("✅ Correct!");
            correctAnswers++;
        }
        else
        {
            Debug.Log("❌ Wrong!");
        }

        StartCoroutine(FlashButton(buttonRenderer, isCorrect));

        if (isCorrect)
        {
            currentQuestionIndex++;

            if (currentQuestionIndex < totalQuestions)
            {
                ShowCurrentQuestion();
            }
            else
            {
                Debug.Log("🏁 Quiz completed!");
                StartCoroutine(HandleQuizComplete());
            }
        }
    }

    private IEnumerator FlashButton(Renderer buttonRenderer, bool correct)
    {
        if (buttonRenderer != null)
        {
            buttonRenderer.material = correct ? correctMaterial : wrongMaterial;
        }

        if (audioSource != null)
        {
            audioSource.PlayOneShot(correct ? correctSound : wrongSound);
        }

        yield return new WaitForSeconds(0.5f);

        if (buttonRenderer != null && defaultButtonMaterial != null)
        {
            buttonRenderer.material = defaultButtonMaterial;
        }
    }

    private IEnumerator HandleQuizComplete()
{
    questionText.text = "🎉 Quiz Complete!";
    yield return new WaitForSeconds(2f);

    Debug.Log("📚 Quiz finished! Checking blueprint progress...");

    if (GameManager.Instance != null)
    {
        BlueprintStructure[] structures = FindObjectsOfType<BlueprintStructure>();

        bool allPlaced = true;
        foreach (var bp in structures)
        {
            if (!bp.IsCompleted())
            {
                allPlaced = false;
                break;
            }
        }

        if (allPlaced)
        {
            Debug.Log("🏆 Both blueprint and quiz complete! Showing Victory...");
            GameManager.Instance.ShowVictory();
        }
        else
        {
            Debug.Log("🛠️ Quiz finished but blueprints not ready yet. Waiting...");
            // Don't show victory yet
        }
    }
}
    public bool IsQuizCompleted()
    {
        return correctAnswers >= totalQuestions;
    }
}
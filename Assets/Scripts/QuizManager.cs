using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    public Toggle answerA, answerB, answerC;
    public TextMeshProUGUI feedbackText;

    public void SubmitAnswer()
    {
        if (answerB.isOn) // ✅ correct answer
        {
            feedbackText.text = "✅ Correct!";
        }
        else
        {
            feedbackText.text = "❌ Incorrect. Try again!";
        }
    }
}
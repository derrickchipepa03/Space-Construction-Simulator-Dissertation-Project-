using UnityEngine;

public class AnswerButton : MonoBehaviour
{
    private InfoPanelManager quizManager;
    private int answerIndex;

    public void Setup(InfoPanelManager manager, int index)
    {
        quizManager = manager;
        answerIndex = index;
    }

    private void OnMouseDown()
    {
        if (quizManager != null)
        {
            Renderer renderer = GetComponent<Renderer>();
            quizManager.AnswerSelected(answerIndex, renderer);
        }
    }
}
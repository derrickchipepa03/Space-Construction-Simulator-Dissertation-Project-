using UnityEngine;
using TMPro;

public class RobotNameDisplay : MonoBehaviour
{
    public TextMeshProUGUI nameText;

    void Start()
    {
        string robotName = PlayerPrefs.GetString("RobotName", "Robo-Unit");
        if (nameText != null)
            nameText.text = robotName;
    }
}
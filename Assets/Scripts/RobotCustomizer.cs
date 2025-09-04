using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class RobotCustomization : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_InputField nameInput;
    public Button redButton, blueButton, greenButton;
    public Button startGameButton;
    public TextMeshProUGUI confirmationText;

    [Header("Robot References")]
    public Renderer[] robotRenderers;
    public TextMeshProUGUI robotNameDisplay;

    [Header("Materials")]
    public Material redMaterial, blueMaterial, greenMaterial;

    private string playerName;
    private Material selectedMaterial;

    private void Start()
    {
        StartCoroutine(ShowCursorDelayed());

        // Restore saved data
        playerName = PlayerPrefs.GetString("RobotName", "Robo-Unit");
        int matIndex = PlayerPrefs.GetInt("RobotColor", 0);
        selectedMaterial = GetMaterialByIndex(matIndex);

        nameInput.text = playerName;
        UpdateRobotAppearance();

        redButton.onClick.AddListener(() => SelectColor(0));
        blueButton.onClick.AddListener(() => SelectColor(1));
        greenButton.onClick.AddListener(() => SelectColor(2));
        startGameButton.onClick.AddListener(StartGame);
    }

    IEnumerator ShowCursorDelayed()
    {
        yield return null; // Wait 1 frame to avoid Unity override

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        Debug.Log("🎯 Cursor should now be visible and unlocked.");
    }

    void SelectColor(int index)
    {
        selectedMaterial = GetMaterialByIndex(index);
        PlayerPrefs.SetInt("RobotColor", index);
        UpdateRobotAppearance();
    }

    Material GetMaterialByIndex(int index)
    {
        switch (index)
        {
            case 1: return blueMaterial;
            case 2: return greenMaterial;
            default: return redMaterial;
        }
    }

    void StartGame()
    {
        playerName = nameInput.text;
        PlayerPrefs.SetString("RobotName", playerName);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Level_01");
    }

    void UpdateRobotAppearance()
{
    if (robotRenderers != null && selectedMaterial != null)
    {
        foreach (Renderer rend in robotRenderers)
        {
            rend.material = selectedMaterial;
        }
    }

    if (robotNameDisplay)
        robotNameDisplay.text = playerName;
}
}
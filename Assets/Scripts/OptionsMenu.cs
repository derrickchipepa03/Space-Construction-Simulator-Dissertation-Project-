using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // ✅ Needed for scene switching

public class OptionsMenu : MonoBehaviour
{
    public GameObject optionsPanel; // ✅ Main Options Menu
    public GameObject settingsPanel, keybindsPanel, howToPlayPanel; // ✅ Sub-Panels

    public Button settingsTab, keybindsTab, howToPlayTab, mainMenuButton; // ✅ Menu buttons
    public Button backButtonSettings, backButtonKeybinds, backButtonHowToPlay; // ✅ Back buttons

    public Slider sensitivitySlider; // ✅ Sensitivity slider
    public GameObject crosshair; // ✅ Crosshair UI (Assign in Inspector)

    private bool isOptionsOpen = false;

    void Start()
    {
        optionsPanel.SetActive(false); // ✅ Ensure the menu is hidden at the start
        settingsPanel.SetActive(false);
        keybindsPanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        // ✅ Assign button listeners
        settingsTab.onClick.AddListener(() => OpenSubPanel(settingsPanel));
        keybindsTab.onClick.AddListener(() => OpenSubPanel(keybindsPanel));
        howToPlayTab.onClick.AddListener(() => OpenSubPanel(howToPlayPanel));
        mainMenuButton.onClick.AddListener(ReturnToMainMenu); // ✅ Load Main Menu scene

        // ✅ Assign Back Buttons
        backButtonSettings.onClick.AddListener(ShowMainOptions);
        backButtonKeybinds.onClick.AddListener(ShowMainOptions);
        backButtonHowToPlay.onClick.AddListener(ShowMainOptions);

        // ✅ Load & Apply Sensitivity Setting
        sensitivitySlider.value = PlayerPrefs.GetFloat("MouseSensitivity", 100);
        sensitivitySlider.onValueChanged.AddListener(UpdateSensitivity);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            ToggleOptions();
        }
    }

    public void ToggleOptions()
    {
        isOptionsOpen = !isOptionsOpen;
        optionsPanel.SetActive(isOptionsOpen);

        // ✅ Toggle Cursor Visibility
        Cursor.lockState = isOptionsOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOptionsOpen;

        // ✅ Hide/Show Crosshair
        if (crosshair != null)
        {
            crosshair.SetActive(!isOptionsOpen); // ✅ Disables crosshair when options open
            Debug.Log(isOptionsOpen ? "🔴 Crosshair Hidden" : "🟢 Crosshair Visible");
        }
        else
        {
            Debug.LogError("❌ Crosshair reference missing in OptionsMenu!");
        }

        // ✅ Disable Player Movement & Look when Options is Open
        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
        MouseLook mouseLook = FindObjectOfType<MouseLook>();

        if (playerMovement != null) playerMovement.SetMovementEnabled(!isOptionsOpen);
        if (mouseLook != null) mouseLook.SetLookEnabled(!isOptionsOpen);

        // ✅ Ensure Main Options Panel is visible when opening
        if (isOptionsOpen) ShowMainOptions();
    }

    void UpdateSensitivity(float value)
    {
        MouseLook mouseLook = FindObjectOfType<MouseLook>();
        if (mouseLook != null)
        {
            mouseLook.SetSensitivity(value);
            PlayerPrefs.SetFloat("MouseSensitivity", value);
            PlayerPrefs.Save();
        }
    }

    // ✅ **Only Show the Selected Panel (Hide Everything Else)**
    void OpenSubPanel(GameObject panelToShow)
    {
        optionsPanel.SetActive(false); // ✅ Hide main menu when switching to a sub-panel
        settingsPanel.SetActive(false);
        keybindsPanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        panelToShow.SetActive(true); // ✅ Show only the selected panel
    }

    // ✅ **Return to Main Options Menu (Hide All Sub-Panels)**
    void ShowMainOptions()
    {
        optionsPanel.SetActive(true);
        settingsPanel.SetActive(false);
        keybindsPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    // ✅ **Return to the Main Menu Scene**
    void ReturnToMainMenu()
    {
        Debug.Log("🔄 Returning to Main Menu...");
        Time.timeScale = 1f; // ✅ Reset game time in case it was paused
        SceneManager.LoadScene("Main Menu"); // ✅ Change to your actual scene name
    }
}
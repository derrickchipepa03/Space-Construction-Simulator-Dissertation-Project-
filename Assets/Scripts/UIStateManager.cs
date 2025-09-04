using UnityEngine;
using System.Collections.Generic;

public class UIStateManager : MonoBehaviour
{
    public static UIStateManager Instance;

    [Header("Tracked UI Panels")]
    public List<GameObject> uiPanels = new List<GameObject>();

    [HideInInspector]
    public bool isUIOpen = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        // Check if any panel is currently open
        isUIOpen = IsAnyPanelOpen();

        // Handle game pause & cursor
        HandleGamePause(isUIOpen);
    }

    private bool IsAnyPanelOpen()
    {
        foreach (var panel in uiPanels)
        {
            if (panel != null && panel.activeInHierarchy)
                return true;
        }
        return false;
    }

    private void HandleGamePause(bool pause)
    {
        // 🕹️ Pause movement by freezing time (optional)
        Time.timeScale = pause ? 0f : 1f;

        // 🖱️ Cursor visibility
        Cursor.visible = pause;
        Cursor.lockState = pause ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
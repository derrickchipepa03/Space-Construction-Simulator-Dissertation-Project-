using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public GameObject inventoryPanel;
    public GameObject crosshair;
    public GameObject slotPrefab;
    public Transform inventoryGrid;
    private InventorySlot[] inventorySlots;
    private bool isInventoryOpen = false;

    private PlayerMovement playerMovement;
    private MouseLook mouseLook;

    [Header("Predefined Items")]
    public List<InventoryItem> predefinedItems; // ✅ Satellite parts added here
  
    private void Start()
    {
        // ✅ Setup singleton safely without Awake()
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(this);
            return;
        }

        if (inventoryPanel == null || slotPrefab == null || inventoryGrid == null)
        {
            Debug.LogError("❌ Missing InventoryPanel, SlotPrefab, or InventoryGrid in Inspector!");
            return;
        }

        Debug.Log("🚀 InventoryManager is running!");

        inventoryPanel.SetActive(false);
        isInventoryOpen = false;

        if (crosshair != null)
        {
            crosshair.SetActive(true);
        }

        playerMovement = FindObjectOfType<PlayerMovement>();
        mouseLook = FindObjectOfType<MouseLook>();

        InitializeInventory();
        AddPredefinedItems();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("🔄 'I' key detected! Toggling inventory...");
            ToggleInventory();
        }
    }

    private void ToggleInventory()
    {
        if (inventoryPanel == null) return;

        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        isInventoryOpen = inventoryPanel.activeSelf;

        if (crosshair != null)
        {
            crosshair.SetActive(!isInventoryOpen);
        }

        if (isInventoryOpen)
        {
            EnableMouseCursor();
            DisablePlayerControl();
        }
        else
        {
            DisableMouseCursor();
            EnablePlayerControl();
        }

        Debug.Log(isInventoryOpen ? "✅ Inventory Opened." : "❌ Inventory Closed.");
    }

    private void EnableMouseCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void DisableMouseCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void InitializeInventory()
    {
        inventorySlots = new InventorySlot[36];

        for (int i = 0; i < 36; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, inventoryGrid);
            inventorySlots[i] = newSlot.GetComponent<InventorySlot>();
        }
    }

    private void DisablePlayerControl()
    {
        if (playerMovement == null)
            playerMovement = FindObjectOfType<PlayerMovement>();

        if (mouseLook == null)
            mouseLook = FindObjectOfType<MouseLook>();

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (mouseLook != null)
            mouseLook.enabled = false;

        Debug.Log("🔴 Player movement & look disabled.");
    }

    private void EnablePlayerControl()
    {
        if (playerMovement == null)
            playerMovement = FindObjectOfType<PlayerMovement>();

        if (mouseLook == null)
            mouseLook = FindObjectOfType<MouseLook>();

        if (playerMovement != null)
            playerMovement.enabled = true;

        if (mouseLook != null)
            mouseLook.enabled = true;

        Debug.Log("🟢 Player movement & look enabled.");
    }

    // ✅ **New Method to Add Predefined Items**
    private void AddPredefinedItems()
    {
        foreach (var item in predefinedItems)
        {
            if (item != null && item.isPredefined)
            {
                AddItemToInventory(item);
            }
        }
    }

      public void AddItemToInventory(InventoryItem newItem)
    {
        foreach (var slot in inventorySlots)
        {
            if (!slot.HasItem())
            {
                slot.AssignItem(newItem);
                Debug.Log($"✅ Added {newItem.itemName} to inventory.");
                return;
            }
        }
        Debug.Log("❌ Inventory full! Could not add item.");
    }

    public bool HasRequiredItem(InventoryItem item, int requiredAmount)
    {
        int count = 0;

        foreach (var slot in inventorySlots)
        {
            if (slot != null && slot.HasItem() && slot.GetItem() == item)
            {
                count++;
                if (count >= requiredAmount)
                    return true;
            }
        }

        return false;
    }

    public void RemoveItem(InventoryItem item, int amount)
    {
        int removed = 0;

        foreach (var slot in inventorySlots)
        {
            if (slot != null && slot.HasItem() && slot.GetItem() == item)
            {
                slot.ClearSlot();
                removed++;

                if (removed >= amount)
                {
                    Debug.Log($"✅ Removed {amount}x {item.itemName} from inventory.");
                    return;
                }
            }
        }
    }
}

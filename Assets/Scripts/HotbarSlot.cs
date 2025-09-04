using UnityEngine;
using UnityEngine.UI;

public class HotbarSlot : MonoBehaviour
{
    public Image icon;
    private InventoryItem assignedItem;

    private void Awake()
    {
        if (icon == null)
        {
            icon = GetComponent<Image>(); // Assign icon dynamically if not set in Inspector
        }
    }

    public void AssignItem(InventoryItem newItem)
    {
        assignedItem = newItem;

        if (assignedItem != null && icon != null)
        {
            icon.sprite = assignedItem.itemIcon;
            icon.enabled = true;
            Debug.Log($"✅ Assigned {assignedItem.itemName} to hotbar slot {gameObject.name}");
        }
        else
        {
            Debug.LogError($"❌ AssignItem Failed: {newItem} is NULL!");
            ClearSlot();
        }
    }

    public void ClearSlot()
    {
        assignedItem = null;
        if (icon != null)
        {
            icon.sprite = null;
            icon.enabled = false;
        }
    }

    public InventoryItem GetItem()
    {
        return assignedItem;
    }

    public bool IsOccupied()
    {
        return assignedItem != null;
    }
}
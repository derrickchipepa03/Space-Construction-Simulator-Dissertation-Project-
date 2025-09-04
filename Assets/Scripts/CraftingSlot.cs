using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CraftingSlot : MonoBehaviour, IDropHandler
{
    public Image icon;
    private InventoryItem assignedItem;
    private int itemCount = 0;

    private void Awake()
    {
        if (icon == null)
        {
            icon = GetComponent<Image>(); // Assign icon dynamically if not set in Inspector
        }
    }

    public void AssignItem(InventoryItem newItem, int amount = 1)
    {
        if (assignedItem == null)
        {
            assignedItem = newItem;
            itemCount = amount;
            UpdateSlotUI();
        }
        else if (assignedItem == newItem)
        {
            itemCount += amount;
            UpdateSlotUI();
        }
    }

    public void ClearSlot()
    {
        assignedItem = null;
        itemCount = 0;
        UpdateSlotUI();
    }

    private void UpdateSlotUI()
    {
        if (assignedItem != null)
        {
            icon.sprite = assignedItem.itemIcon;
            icon.enabled = true;
        }
        else
        {
            icon.sprite = null;
            icon.enabled = false;
        }
    }

    public InventoryItem GetItem()
    {
        return assignedItem;
    }

    public int GetItemCount()
    {
        return itemCount;
    }

    public void RemoveItems(int amount)
    {
        itemCount -= amount;
        if (itemCount <= 0)
        {
            ClearSlot();
        }
        else
        {
            UpdateSlotUI();
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        InventorySlot draggedSlot = eventData.pointerDrag?.GetComponent<InventorySlot>();
        if (draggedSlot == null) return;

        InventoryItem draggedItem = draggedSlot.GetItem();
        if (draggedItem == null) return;

        AssignItem(draggedItem, 1);
    }
}

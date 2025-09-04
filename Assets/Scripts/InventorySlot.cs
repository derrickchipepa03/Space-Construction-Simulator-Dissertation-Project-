using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerClickHandler
{
    public Image icon;
    private InventoryItem assignedItem;
    private CanvasGroup canvasGroup;
    private Outline outline;
    private static InventorySlot selectedSlot;

    private void Awake()
    {
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
        outline = gameObject.AddComponent<Outline>();
        outline.effectColor = Color.gray;
        outline.effectDistance = new Vector2(1, 1);
    }

    public void AssignItem(InventoryItem newItem)
    {
        if (newItem == null)
        {
            Debug.LogError("❌ Attempted to assign a NULL item!");
            return;
        }

        assignedItem = newItem;
        icon.sprite = assignedItem.itemIcon;
        icon.enabled = assignedItem.itemIcon != null;

        Debug.Log($"✅ Assigned item {assignedItem.itemName} to {gameObject.name}");
    }

    public void ClearSlot()
    {
        assignedItem = null;
        icon.sprite = null;
        icon.enabled = false;
    }

    public InventoryItem GetItem()
    {
        return assignedItem;
    }

    public bool HasItem()
    {
        return assignedItem != null;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (assignedItem == null) return;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (assignedItem == null) return;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (assignedItem == null) return;
        canvasGroup.blocksRaycasts = true;
    }

    public void OnDrop(PointerEventData eventData)
    {
        InventorySlot draggedSlot = eventData.pointerDrag?.GetComponent<InventorySlot>();
        if (draggedSlot == null || draggedSlot == this) return;

        InventoryItem draggedItem = draggedSlot.assignedItem;
        if (draggedItem == null)
        {
            Debug.LogWarning("⚠ Dragged item is NULL! Ensure it is properly assigned.");
            return;
        }

        AssignItem(draggedItem);
        Debug.Log($"✅ Assigned {draggedItem.itemName} to hotbar slot.");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SelectSlot();
    }

    private void SelectSlot()
    {
        if (selectedSlot != null && selectedSlot != this)
        {
            selectedSlot.outline.effectColor = Color.gray;
        }

        selectedSlot = this;
        outline.effectColor = Color.white;
    }
}

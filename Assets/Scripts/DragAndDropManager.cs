using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DragAndDropManager : MonoBehaviour
{
    public static DragAndDropManager Instance;

    private InventorySlot draggingSlot;
    private InventoryItem draggingItem;
    private GameObject dragVisual;

    void Awake()
    {
        Instance = this;
    }

    public void BeginDrag(InventorySlot slot, InventoryItem item)
    {
        if (item == null || item.itemIcon == null)
        {
            Debug.LogError("❌ BeginDrag: Item or item icon is missing!");
            return;
        }

        draggingSlot = slot;
        draggingItem = item;

        if (dragVisual == null)
        {
            dragVisual = new GameObject("DragVisual", typeof(Image));
            dragVisual.AddComponent<CanvasGroup>().blocksRaycasts = false;
            dragVisual.transform.SetParent(transform, false);
        }

        Image dragImage = dragVisual.GetComponent<Image>();
        dragImage.sprite = item.itemIcon;
        dragImage.rectTransform.sizeDelta = new Vector2(50, 50);
        dragVisual.SetActive(true);
    }

    public void UpdateDragPosition(Vector3 position)
    {
        if (dragVisual != null)
        {
            dragVisual.transform.position = position;
        }
    }

   public void EndDrag(PointerEventData eventData)
{
    if (draggingSlot != null && dragVisual != null)
    {
        Destroy(dragVisual);
        dragVisual = null;

        // Clear original slot
        draggingSlot.ClearSlot();

        draggingSlot = null;
        draggingItem = null;
    }
}
}
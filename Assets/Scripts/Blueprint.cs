using UnityEngine;

public class Blueprint : MonoBehaviour
{
    public Material validMaterial;
    public Material invalidMaterial;
    private Renderer blueprintRenderer;
    private bool canPlace = true;
    public InventoryItem requiredItem;
    public int requiredAmount = 1;

    private void Start()
    {
        blueprintRenderer = GetComponent<Renderer>();
        SetValidPlacement(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ground"))
        {
            SetValidPlacement(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        SetValidPlacement(true);
    }

    private void SetValidPlacement(bool valid)
    {
        canPlace = valid;
        blueprintRenderer.material = valid ? validMaterial : invalidMaterial;
    }

    public bool CanPlace()
    {
        return canPlace;
    }

    public bool TryBuild()
{
    InventoryManager inventory = FindObjectOfType<InventoryManager>();

    if (!CanPlace() || inventory == null)
    {
        Debug.Log("❌ Cannot place: Invalid position or InventoryManager missing.");
        return false;
    }

    if (inventory.HasRequiredItem(requiredItem, requiredAmount))
    {
        inventory.RemoveItem(requiredItem, requiredAmount);
        Debug.Log("✅ Item placed successfully!");

        // ✅ Mark the slot below as completed (if it exists)
        BlueprintSlot slot = GetComponent<BlueprintSlot>();
        if (slot != null)
        {
            slot.MarkCompleted();
        }
        else
        {
            Debug.LogWarning("⚠ No BlueprintSlot found on this blueprint object!");
        }

        return true;
    }

    Debug.Log("❌ Missing required item.");
    return false;
}
}
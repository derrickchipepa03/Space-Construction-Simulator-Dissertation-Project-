using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    public InventoryItem resourceItem;
    public int yieldAmount = 1;

    private InventoryManager inventory;

    private void Start()
    {
        inventory = FindObjectOfType<InventoryManager>();
        if (inventory == null)
        {
            Debug.LogError("❌ InventoryManager not found in the scene!");
        }
    }

    public void Gather()
    {
        if (inventory != null && resourceItem != null)
        {
            for (int i = 0; i < yieldAmount; i++)
            {
                inventory.AddItemToInventory(resourceItem);
            }

            Debug.Log($"⛏️ Gathered {yieldAmount}x {resourceItem.itemName}");
            Destroy(gameObject);
        }
    }
}
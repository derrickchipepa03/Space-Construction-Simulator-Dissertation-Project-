using UnityEngine;

public class Refinery : MonoBehaviour
{
    public InventoryItem rawOre;
    public InventoryItem refinedMaterial;

    [Header("References")]
    public InventoryManager inventoryManager; // drag your InventoryManager GameObject here

    public void ProcessOre()
    {
        if (inventoryManager != null && inventoryManager.HasRequiredItem(rawOre, 1))
        {
            inventoryManager.RemoveItem(rawOre, 1);
            inventoryManager.AddItemToInventory(refinedMaterial);
            Debug.Log($"🧪 Refined {rawOre.itemName} into {refinedMaterial.itemName}!");
        }
        else
        {
            Debug.Log("❌ Missing required ore!");
        }
    }
}
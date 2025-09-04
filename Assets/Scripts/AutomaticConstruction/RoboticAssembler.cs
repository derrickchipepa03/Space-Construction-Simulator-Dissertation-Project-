using UnityEngine;

public class RoboticAssembler : MonoBehaviour
{
    public InventoryItem inputMaterial;
    public InventoryItem assembledProduct;

    [Header("References")]
    public InventoryManager inventoryManager; // drag in Unity

    public void AssembleModule()
    {
        if (inventoryManager != null && inventoryManager.HasRequiredItem(inputMaterial, 1))
        {
            inventoryManager.RemoveItem(inputMaterial, 1);
            inventoryManager.AddItemToInventory(assembledProduct);
            Debug.Log($"🤖 Assembled {assembledProduct.itemName}!");
        }
        else
        {
            Debug.Log("❌ Missing input material!");
        }
    }
}
using UnityEngine;

[CreateAssetMenu(fileName = "NewInventoryItem", menuName = "Inventory/Item")]
public class InventoryItem : ScriptableObject
{
    public string itemName;
    public Sprite itemIcon;
    public GameObject itemPrefab; // Make sure this is assigned in the Inspector
    public bool isPredefined;
}
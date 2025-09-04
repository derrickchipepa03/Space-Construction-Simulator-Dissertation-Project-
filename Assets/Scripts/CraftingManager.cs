using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class CraftingManager : MonoBehaviour
{
    public static CraftingManager Instance;
    public List<CraftingRecipe> recipes;
    public InventorySlot[] craftingGridSlots;
    public InventorySlot outputSlot;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        CheckCraftingGrid();
    }

    private void CheckCraftingGrid()
    {
        List<InventoryItem> placedItems = new List<InventoryItem>();

        foreach (var slot in craftingGridSlots)
        {
            if (slot.HasItem())
            {
                placedItems.Add(slot.GetItem());
            }
        }

        CraftingRecipe matchingRecipe = FindMatchingRecipe(placedItems);
        if (matchingRecipe != null)
        {
            outputSlot.AssignItem(matchingRecipe.outputItem);
            Debug.Log($"✅ Crafted {matchingRecipe.outputItem.itemName}");
        }
        else
        {
            outputSlot.ClearSlot();
        }
    }

    private CraftingRecipe FindMatchingRecipe(List<InventoryItem> placedItems)
    {
        foreach (var recipe in recipes)
        {
            if (MatchesRecipe(recipe, placedItems))
            {
                return recipe;
            }
        }
        return null;
    }

    private bool MatchesRecipe(CraftingRecipe recipe, List<InventoryItem> placedItems)
    {
        if (recipe.ingredients.Count != placedItems.Count) return false;

        foreach (var ingredient in recipe.ingredients)
        {
            if (!placedItems.Contains(ingredient.item)) return false;
        }
        return true;
    }

    public void CraftItem()
    {
        if (outputSlot.HasItem())
        {
            InventoryManager.Instance.AddItemToInventory(outputSlot.GetItem());
            foreach (var slot in craftingGridSlots)
            {
                slot.ClearSlot();
            }
            outputSlot.ClearSlot();
            Debug.Log("🎉 Crafted item added to inventory!");
        }
    }
}

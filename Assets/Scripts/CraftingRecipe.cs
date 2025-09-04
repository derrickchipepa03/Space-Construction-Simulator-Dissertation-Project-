using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CraftingIngredient
{
    public InventoryItem item;
    public int amount;
    public int x;
    public int y;
}

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Crafting/Recipe")]
public class CraftingRecipe : ScriptableObject
{
    public List<CraftingIngredient> ingredients;
    public InventoryItem outputItem;
    public int outputAmount;
}

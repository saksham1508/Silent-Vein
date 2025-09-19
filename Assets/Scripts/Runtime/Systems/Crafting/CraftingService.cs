using UnityEngine;

namespace SilentVein.Systems.Crafting
{
    public sealed class CraftingService : MonoBehaviour
    {
        public bool CanCraft(CraftingRecipe recipe, Systems.Inventory.InventoryService inv)
        {
            if (recipe == null || inv == null) return false;
            foreach (var ing in recipe.inputs)
            {
                if (!inv.Has(ing.item, ing.quantity)) return false;
            }
            return true;
        }

        public bool Craft(CraftingRecipe recipe, Systems.Inventory.InventoryService inv)
        {
            if (!CanCraft(recipe, inv)) return false;
            foreach (var ing in recipe.inputs)
                inv.Consume(ing.item, ing.quantity);
            return inv.TryAdd(recipe.outputItem, recipe.outputQuantity);
        }
    }
}
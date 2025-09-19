using UnityEngine;

namespace SilentVein.Systems.Crafting
{
    [System.Serializable]
    public struct Ingredient
    {
        public SilentVein.Systems.Items.ItemDefinition item;
        [Range(1, 99)] public int quantity;
    }

    [CreateAssetMenu(menuName = "SilentVein/Crafting/Recipe", fileName = "CraftingRecipe")]
    public class CraftingRecipe : ScriptableObject
    {
        [Header("Identity")] public string recipeId = System.Guid.NewGuid().ToString();
        public string displayName;

        [Header("Inputs")] public Ingredient[] inputs;
        [Header("Output")] public SilentVein.Systems.Items.ItemDefinition outputItem;
        [Range(1, 99)] public int outputQuantity = 1;

        [Header("Requirements")] public float craftTime = 1.0f; // seconds
        public bool requiresWorkbench;

        [TextArea] public string notes;
    }
}
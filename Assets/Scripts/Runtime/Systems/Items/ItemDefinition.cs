using UnityEngine;

namespace SilentVein.Systems.Items
{
    public enum ItemCategory
    {
        Resource,
        Consumable,
        Ammo,
        Weapon,
        KeyItem
    }

    [CreateAssetMenu(menuName = "SilentVein/Items/Item Definition", fileName = "ItemDefinition")]
    public class ItemDefinition : ScriptableObject
    {
        [Header("Identity")] public string itemId = System.Guid.NewGuid().ToString();
        public string displayName;
        public ItemCategory category;
        public Sprite icon;
        public GameObject worldPrefab;

        [Header("Stacking")] public bool stackable = true;
        [Range(1, 999)] public int maxStack = 10;

        [Header("Usage")] public bool usable;
        public float useTime = 0.5f; // seconds
        [TextArea] public string description;
    }
}
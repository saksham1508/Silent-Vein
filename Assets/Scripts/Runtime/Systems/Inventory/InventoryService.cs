using UnityEngine;
using SilentVein.Systems.Items;

namespace SilentVein.Systems.Inventory
{
    [System.Serializable]
    public struct InventorySlot
    {
        public ItemDefinition item;
        public int quantity;
    }

    public sealed class InventoryService : MonoBehaviour
    {
        [SerializeField] private int slotCount = 12;
        [SerializeField] private InventorySlot[] slots;

        private void Awake()
        {
            if (slots == null || slots.Length != slotCount) slots = new InventorySlot[slotCount];
        }

        public bool TryAdd(ItemDefinition item, int qty)
        {
            // stack into existing first
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].item == item && item.stackable)
                {
                    int canAdd = Mathf.Min(qty, item.maxStack - slots[i].quantity);
                    slots[i].quantity += canAdd;
                    qty -= canAdd;
                    if (qty <= 0) return true;
                }
            }
            // fill empty slots
            for (int i = 0; i < slots.Length && qty > 0; i++)
            {
                if (slots[i].item == null)
                {
                    int place = item.stackable ? Mathf.Min(qty, item.maxStack) : 1;
                    slots[i].item = item;
                    slots[i].quantity = place;
                    qty -= place;
                }
            }
            return qty <= 0;
        }

        public bool Has(ItemDefinition item, int qty)
        {
            int total = 0;
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].item == item) total += slots[i].quantity;
                if (total >= qty) return true;
            }
            return false;
        }

        public bool Consume(ItemDefinition item, int qty)
        {
            if (!Has(item, qty)) return false;
            for (int i = 0; i < slots.Length && qty > 0; i++)
            {
                if (slots[i].item == item)
                {
                    int take = Mathf.Min(qty, slots[i].quantity);
                    slots[i].quantity -= take;
                    qty -= take;
                    if (slots[i].quantity <= 0) slots[i].item = null;
                }
            }
            return true;
        }

        public InventorySlot[] Snapshot() => (InventorySlot[])slots.Clone();
    }
}
using UnityEngine;

public class ChestUIManager : MonoBehaviour
{
    public static ChestUIManager Instance;

    [Header("Shared Chest UI Slots")]
    public InventorySlot[] sharedSlots;

    [Header("Item Prefab")]
    public InventoryItem itemPrefab;

    public ChestLoader currentChest;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void OpenChest(ChestLoader chest)
    {
        if (chest == null)
            return;

        if (currentChest != null)
        {
            SaveCurrentChest();
        }

        ClearSharedSlots();

        currentChest = chest;

        LoadChestIntoUI();
    }

    public void CloseChest()
    {
        SaveCurrentChest();

        ClearSharedSlots();

        currentChest = null;
    }

    private void LoadChestIntoUI()
    {
        if (currentChest == null)
            return;

        if (currentChest.runtimeData == null)
            return;

        for (int i = 0;
             i < currentChest.runtimeData.items.Count &&
             i < sharedSlots.Length;
             i++)
        {
            ChestItemData itemData =
                currentChest.runtimeData.items[i];

            if (itemData == null)
                continue;

            ItemData item =
                ItemDatabase.Instance.GetItemByName(
                    itemData.itemName);

            if (item == null)
                continue;

            InventoryItem newItem =
                Instantiate(
                    itemPrefab,
                    sharedSlots[i].transform);

            newItem.InitialiseItem(item);

            newItem.count = itemData.amount;

            newItem.RefreshCount();

            sharedSlots[i].currentItem =
                newItem;
        }
    }

    private void SaveCurrentChest()
    {
        if (currentChest == null)
            return;

        currentChest.runtimeData.items.Clear();

        for (int i = 0;
             i < sharedSlots.Length;
             i++)
        {
            if (sharedSlots[i] == null)
                continue;

            if (sharedSlots[i].currentItem == null)
                continue;

            InventoryItem item =
                sharedSlots[i].currentItem;

            ChestItemData data =
                new ChestItemData();

            data.itemName =
                item.item.itemName;

            data.amount =
                item.count;

            currentChest.runtimeData.items.Add(
                data);
        }
    }

    private void ClearSharedSlots()
    {
        if (sharedSlots == null)
            return;

        foreach (InventorySlot slot in sharedSlots)
        {
            if (slot == null)
                continue;

            if (slot.currentItem != null)
            {
                Destroy(slot.currentItem.gameObject);
                slot.currentItem = null;
            }
        }
    }
}

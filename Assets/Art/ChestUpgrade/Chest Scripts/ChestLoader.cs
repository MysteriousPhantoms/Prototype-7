using UnityEngine;

public class ChestLoader : MonoBehaviour
{
    [Header("Save")]
    public string chestID;

    public ChestData chestData;

    public InventorySlot[] chestSlots;

    public InventoryItem itemPrefab;

    private void Start()
    {
        if (SaveManager.Instance != null &&
            SaveManager.Instance.SaveExists())
        {
            return;
        }

        if (chestData == null)
            return;

        for (int i = 0;
             i < chestData.items.Length &&
             i < chestSlots.Length;
             i++)
        {
            ItemData item =
                chestData.items[i];

            if (item == null)
                continue;

            InventoryItem newItem =
                Instantiate(
                    itemPrefab,
                    chestSlots[i].transform);

            newItem.InitialiseItem(item);

            if (chestData.amounts.Length > i)
            {
                newItem.count =
                    chestData.amounts[i];

                newItem.RefreshCount();
            }

            chestSlots[i].currentItem =
                newItem;
        }
    }

    public void ClearChest()
    {
        foreach (InventorySlot slot in chestSlots)
        {
            if (slot.currentItem != null)
            {
                Destroy(
                    slot.currentItem.gameObject);

                slot.currentItem = null;
            }
        }
    }

    public void LoadChestData(
        ChestSaveData saveData)
    {
        ClearChest();

        for (int i = 0;
             i < saveData.items.Count &&
             i < chestSlots.Length;
             i++)
        {
            ItemData item =
                ItemDatabase.Instance
                    .GetItemByName(
                        saveData.items[i].itemName);

            if (item == null)
                continue;

            InventoryItem newItem =
                Instantiate(
                    itemPrefab,
                    chestSlots[i].transform);

            newItem.InitialiseItem(item);

            newItem.count =
                saveData.items[i].amount;

            newItem.RefreshCount();

            chestSlots[i].currentItem =
                newItem;
        }
    }
}

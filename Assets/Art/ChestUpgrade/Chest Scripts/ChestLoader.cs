using UnityEngine;

public class ChestLoader : MonoBehaviour
{
    [Header("Save")]
    public string chestID;

    [Header("Starting Items")]
    public ChestData chestData;

    [HideInInspector]
    public ChestSaveData runtimeData = new ChestSaveData();

    private void Start()
    {
        runtimeData.chestID = chestID;

        if (runtimeData.items.Count > 0)
            return;

        if (chestData == null)
            return;

        for (int i = 0; i < chestData.items.Length; i++)
        {
            if (chestData.items[i] == null)
                continue;

            ChestItemData itemData =
                new ChestItemData();

            itemData.itemName =
                chestData.items[i].itemName;

            itemData.amount =
                (chestData.amounts.Length > i)
                    ? chestData.amounts[i]
                    : 1;

            runtimeData.items.Add(itemData);
        }
    }

    public void LoadChestData(ChestSaveData saveData)
    {
        runtimeData = saveData;
    }
}

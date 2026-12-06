using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    
    public static bool LoadingFromSave;

    private string savePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        savePath =
            Application.persistentDataPath +
            "/save.json";
    }

    private void Update()
    {
        if (Keyboard.current.f5Key.wasPressedThisFrame)
        {
            SaveGame();
        }

        if (Keyboard.current.f9Key.wasPressedThisFrame)
        {
            LoadGame();
        }
    }

    public void SaveGame()
    {
        SaveData data =
            new SaveData();

        data.currentScene =
            SceneManager.GetActiveScene().name;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            data.playerX =
                player.transform.position.x;

            data.playerY =
                player.transform.position.y;
        }

        if (CosmicPetalManager.Instance != null)
        {
            data.petalsCollected =
                CosmicPetalManager.Instance.petalsCollected;

            data.flowerSpawned =
                CosmicPetalManager.Instance.petalsCollected >=
                CosmicPetalManager.Instance.petalsRequired;
        }

        if (BridgeSaveSystem.Instance != null)
        {
            data.builtBridges =
                new System.Collections.Generic.List<string>(
                    BridgeSaveSystem.Instance.builtBridges);
        }

        if (ResourceSaveSystem.Instance != null)
        {
            data.destroyedObjects =
                new System.Collections.Generic.List<string>(
                    ResourceSaveSystem.Instance.destroyedObjects);
        }

        if (ChestSaveSystem.Instance != null)
        {
            foreach (ChestLoader chest in
                     ChestSaveSystem.Instance.allChests)
            {
                ChestSaveData chestSave =
                    new ChestSaveData();

                chestSave.chestID =
                    chest.chestID;

                foreach (ChestItemData item in
                         chest.runtimeData.items)
                {
                    ChestItemData itemData =
                        new ChestItemData();

                    itemData.itemName =
                        item.itemName;

                    itemData.amount =
                        item.amount;

                    chestSave.items.Add(
                        itemData);
                }

                data.chests.Add(
                    chestSave);
            }
        }

        InventoryManager inventory =
            InventoryManager.Instance;

        if (inventory != null)
        {
            foreach (InventorySlot slot in
                     inventory.inventorySlots)
            {
                if (slot.currentItem == null)
                    continue;

                InventorySlotData slotData =
                    new InventorySlotData();

                slotData.itemName =
                    slot.currentItem.item.itemName;

                slotData.amount =
                    slot.currentItem.count;

                data.inventory.Add(slotData);
            }

            foreach (InventorySlot slot in
                     inventory.toolbarSlots)
            {
                if (slot.currentItem == null)
                    continue;

                InventorySlotData slotData =
                    new InventorySlotData();

                slotData.itemName =
                    slot.currentItem.item.itemName;

                slotData.amount =
                    slot.currentItem.count;

                data.toolbar.Add(slotData);
            }
        }

        string json =
            JsonUtility.ToJson(
                data,
                true);

        File.WriteAllText(
            savePath,
            json);

        Debug.Log("Game Saved");

        if (SaveNotificationUI.Instance != null)
        {
            SaveNotificationUI.Instance
                .ShowMessage(
                    "Game Saved");
        }

        Debug.Log(savePath);
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No Save Found");

            if (SaveNotificationUI.Instance != null)
            {
                SaveNotificationUI.Instance
                    .ShowMessage("No Save Found");
            }

            return;
        }

        string json =
            File.ReadAllText(savePath);

        SaveData data =
            JsonUtility.FromJson<SaveData>(
                json);

        InventoryManager inventory =
            InventoryManager.Instance;

        if (inventory == null)
            return;

        foreach (InventorySlot slot in
                 inventory.inventorySlots)
        {
            if (slot.currentItem != null)
            {
                Destroy(
                    slot.currentItem.gameObject);

                slot.currentItem = null;
            }
        }

        foreach (InventorySlot slot in
                 inventory.toolbarSlots)
        {
            if (slot.currentItem != null)
            {
                Destroy(
                    slot.currentItem.gameObject);

                slot.currentItem = null;
            }
        }

        for (int i = 0;
             i < data.inventory.Count &&
             i < inventory.inventorySlots.Length;
             i++)
        {
            ItemData item =
                ItemDatabase.Instance.GetItemByName(
                    data.inventory[i].itemName);

            if (item == null)
                continue;

            InventoryItem newItem =
                Instantiate(
                    inventory.inventoryItemPrefab,
                    inventory.inventorySlots[i].transform);

            newItem.InitialiseItem(item);

            newItem.count =
                data.inventory[i].amount;

            newItem.RefreshCount();

            inventory.inventorySlots[i]
                .currentItem = newItem;
        }

        for (int i = 0;
             i < data.toolbar.Count &&
             i < inventory.toolbarSlots.Length;
             i++)
        {
            ItemData item =
                ItemDatabase.Instance.GetItemByName(
                    data.toolbar[i].itemName);

            if (item == null)
                continue;

            InventoryItem newItem =
                Instantiate(
                    inventory.inventoryItemPrefab,
                    inventory.toolbarSlots[i].transform);

            newItem.InitialiseItem(item);

            newItem.count =
                data.toolbar[i].amount;

            newItem.RefreshCount();

            inventory.toolbarSlots[i]
                .currentItem = newItem;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.transform.position =
                new Vector3(
                    data.playerX,
                    data.playerY,
                    player.transform.position.z);
        }

        if (CosmicPetalManager.Instance != null)
        {
            CosmicPetalManager.Instance.petalsCollected =
                data.petalsCollected;

            CosmicPetalManager.Instance.RefreshUI();
        }

        if (BridgeSaveSystem.Instance != null)
        {
            BridgeSaveSystem.Instance.builtBridges =
                new System.Collections.Generic.List<string>(
                    data.builtBridges);
        }

        if (ResourceSaveSystem.Instance != null)
        {
            ResourceSaveSystem.Instance.destroyedObjects =
                new System.Collections.Generic.List<string>(
                    data.destroyedObjects);
        }

        if (ChestSaveSystem.Instance != null)
        {
            foreach (ChestSaveData chestData in
                     data.chests)
            {
                foreach (ChestLoader chest in
                         ChestSaveSystem.Instance.allChests)
                {
                    if (chest.chestID ==
                        chestData.chestID)
                    {
                        chest.LoadChestData(
                            chestData);

                        break;
                    }
                }
            }
        }

        BridgeBuilder[] bridges =
            FindObjectsByType<BridgeBuilder>(
                FindObjectsSortMode.None);

        foreach (BridgeBuilder bridge in bridges)
        {
            if (BridgeSaveSystem.Instance == null)
                continue;

            if (BridgeSaveSystem.Instance
                .IsBridgeBuilt(
                    bridge.bridgeID))
            {
                bridge.RestoreBridge();
            }
        }

        SaveableResource[] resources =
            FindObjectsByType<SaveableResource>(
                FindObjectsSortMode.None);

        foreach (SaveableResource resource in resources)
        {
            if (ResourceSaveSystem.Instance == null)
                continue;

            if (ResourceSaveSystem.Instance
                .IsDestroyed(
                    resource.objectID))
            {
                Destroy(resource.gameObject);
            }
        }

        Debug.Log("Game Loaded");

        if (SaveNotificationUI.Instance != null)
        {
            SaveNotificationUI.Instance
                .ShowMessage(
                    "Game Loaded");
        }
    }

    public void SaveGameButton()
    {
        Debug.Log("SAVE BUTTON PRESSED");

        SaveGame();

        if (SaveNotificationUI.Instance != null)
        {
            SaveNotificationUI.Instance
                .ShowMessage("Game Saved");
        }
    }

    public void LoadGameButton()
    {
        Debug.Log("LOAD BUTTON PRESSED");

        LoadGame();

        if (SaveNotificationUI.Instance != null)
        {
            SaveNotificationUI.Instance
                .ShowMessage("Game Loaded");
        }
    }

    public bool SaveExists()
    {
        return File.Exists(savePath);
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);

            Debug.Log("Save Deleted");

            if (SaveNotificationUI.Instance != null)
            {
                SaveNotificationUI.Instance
                    .ShowMessage(
                        "Progress Reset");
            }
        }
        else
        {
            if (SaveNotificationUI.Instance != null)
            {
                SaveNotificationUI.Instance
                    .ShowMessage(
                        "No Save Found");
            }
        }
    }
}

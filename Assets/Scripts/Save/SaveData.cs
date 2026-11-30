using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public string currentScene;

    public float playerX;
    public float playerY;

    public int petalsCollected;

    public bool flowerSpawned;

    public List<string> builtBridges =
        new List<string>();

    public List<string> destroyedObjects =
        new List<string>();

    public List<ChestSaveData> chests =
        new List<ChestSaveData>();
    
    public List<InventorySlotData> inventory =
        new List<InventorySlotData>();

    public List<InventorySlotData> toolbar =
        new List<InventorySlotData>();
}

[Serializable]
public class InventorySlotData
{
    public string itemName;

    public int amount;
}

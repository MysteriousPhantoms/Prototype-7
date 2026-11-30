using System;
using System.Collections.Generic;

[Serializable]
public class ChestItemData
{
    public string itemName;

    public int amount;
}

[Serializable]
public class ChestSaveData
{
    public string chestID;

    public List<ChestItemData> items =
        new List<ChestItemData>();
}

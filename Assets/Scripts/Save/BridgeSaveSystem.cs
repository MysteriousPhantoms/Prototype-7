using System.Collections.Generic;
using UnityEngine;

public class BridgeSaveSystem : MonoBehaviour
{
    public static BridgeSaveSystem Instance;

    public List<string> builtBridges =
        new List<string>();

    private void Awake()
    {
        Instance = this;
    }

    public bool IsBridgeBuilt(string bridgeID)
    {
        return builtBridges.Contains(
            bridgeID);
    }

    public void RegisterBridge(string bridgeID)
    {
        if (!builtBridges.Contains(bridgeID))
        {
            builtBridges.Add(bridgeID);
        }
    }
}

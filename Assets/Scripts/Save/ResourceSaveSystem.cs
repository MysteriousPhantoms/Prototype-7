using System.Collections.Generic;
using UnityEngine;

public class ResourceSaveSystem : MonoBehaviour
{
    public static ResourceSaveSystem Instance;

    public List<string> destroyedObjects =
        new List<string>();

    private void Awake()
    {
        Instance = this;
    }

    public bool IsDestroyed(string objectID)
    {
        return destroyedObjects.Contains(
            objectID);
    }

    public void RegisterDestroyed(
        string objectID)
    {
        if (!destroyedObjects.Contains(
                objectID))
        {
            destroyedObjects.Add(
                objectID);
        }
    }
}

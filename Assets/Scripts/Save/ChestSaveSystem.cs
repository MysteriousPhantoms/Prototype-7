using UnityEngine;

public class ChestSaveSystem : MonoBehaviour
{
    public static ChestSaveSystem Instance;

    public ChestLoader[] allChests;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        allChests =
            FindObjectsByType<ChestLoader>(
                FindObjectsSortMode.None);
    }
}

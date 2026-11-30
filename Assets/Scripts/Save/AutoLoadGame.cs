using UnityEngine;

public class AutoLoadGame : MonoBehaviour
{
    private void Start()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.LoadGame();
        }

        Destroy(gameObject);
    }
}

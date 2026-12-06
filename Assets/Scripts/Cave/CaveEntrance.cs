using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CaveEntrance : MonoBehaviour
{
    public string caveSceneName =
        "Cave";

    public string destinationSpawnPoint =
        "CaveEntrance";

    private bool playerNearby;

    private void Update()
    {
        if (!playerNearby)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance
                        .spawnPointID =
                    destinationSpawnPoint;

                Debug.Log(
                    "Setting Spawn Point: " +
                    destinationSpawnPoint);
            }

            SceneManager.LoadScene(
                caveSceneName);
        }
    }

    private void OnTriggerEnter2D(
        Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(
        Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}

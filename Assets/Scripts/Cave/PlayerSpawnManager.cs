using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    private void Start()
    {
        Debug.Log(
            "LoadingFromSave = " +
            SaveManager.LoadingFromSave);

        if (SceneTransitionManager.Instance != null)
        {
            Debug.Log(
                "SpawnPointID = " +
                SceneTransitionManager.Instance.spawnPointID);
        }

        if (SaveManager.LoadingFromSave)
        {
            Debug.Log(
                "Skipped because loading save");

            return;
        }

        if (SceneTransitionManager.Instance == null)
            return;

        if (string.IsNullOrEmpty(
                SceneTransitionManager.Instance.spawnPointID))
            return;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        SpawnPoint[] points =
            FindObjectsByType<SpawnPoint>(
                FindObjectsSortMode.None);

        foreach (SpawnPoint point in points)
        {
            if (point.spawnPointID ==
                SceneTransitionManager.Instance.spawnPointID)
            {
                Debug.Log(
                    "Moving player to " +
                    point.spawnPointID);

                player.transform.position =
                    point.transform.position;

                break;
            }
        }
    }
}

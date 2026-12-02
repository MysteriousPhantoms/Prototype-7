using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    private void Start()
    {
        if (SaveManager.LoadingFromSave)
        {
            return;
        }

        if (SceneTransitionManager.Instance == null)
            return;

        if (string.IsNullOrEmpty(
                SceneTransitionManager.Instance.spawnPointID))
            return;

        GameObject player =
            GameObject.FindGameObjectWithTag(
                "Player");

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
                player.transform.position =
                    point.transform.position;

                break;
            }
        }
    }
}

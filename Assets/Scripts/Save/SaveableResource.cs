using UnityEngine;

public class SaveableResource : MonoBehaviour
{
    public string objectID;

    private void Start()
    {
        if (ResourceSaveSystem.Instance == null)
            return;

        if (ResourceSaveSystem.Instance
            .IsDestroyed(objectID))
        {
            Destroy(gameObject);
        }
    }

    public void RegisterDestroyed()
    {
        if (ResourceSaveSystem.Instance != null)
        {
            ResourceSaveSystem.Instance
                .RegisterDestroyed(
                    objectID);
        }
    }
}

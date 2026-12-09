using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData item;

    private void OnTriggerEnter2D(
        Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (item == null)
            return;

        if (InventoryManager.Instance == null)
            return;

        InventoryManager.Instance.AddItem(item);
        
        if (AudioManager.Instance != null)
        {
            if (item.itemName.ToLower().Contains("petal"))
            {
                AudioManager.Instance.Play(
                    AudioManager.Instance.petalPickup);
            }
            else
            {
                AudioManager.Instance.Play(
                    AudioManager.Instance.itemPickup);
            }
        }

        if (PickupNotification.Instance != null)
        {
            PickupNotification.Instance.Show(item);
        }

        Destroy(gameObject);
    }
}

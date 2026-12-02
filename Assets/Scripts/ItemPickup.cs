using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPickup : MonoBehaviour
{
    public ItemData item;

    public float pickupDistance = 1.5f;

    private void Update()
    {
        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;

        GameObject player =
            GameObject.FindGameObjectWithTag(
                "Player");

        if (player == null)
            return;

        float distance =
            Vector2.Distance(
                transform.position,
                player.transform.position);

        if (distance > pickupDistance)
            return;

        InventoryManager inventory =
            InventoryManager.Instance;

        if (inventory == null)
        {
            Debug.LogError(
                "No InventoryManager found!");

            return;
        }

        if (item == null)
        {
            Debug.LogError(
                "Item not assigned!");

            return;
        }

        inventory.AddItem(item);

        Destroy(gameObject);
    }
}

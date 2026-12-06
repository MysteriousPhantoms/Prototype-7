using UnityEngine;
using UnityEngine.InputSystem;

public class CaveTeleport : MonoBehaviour
{
    public Transform destination;

    private bool playerNearby;
    private bool used;

    private void Update()
    {
        if (!playerNearby)
            return;

        if (used)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag(
                    "Player");

            if (player == null)
                return;

            used = true;

            CaveCutscene.Instance.Play(
                player.transform,
                destination);
        }
    }

    private void OnTriggerEnter2D(
        Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    private void OnTriggerExit2D(
        Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }
}

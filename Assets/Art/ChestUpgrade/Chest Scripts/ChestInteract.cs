using UnityEngine;
using UnityEngine.InputSystem;

public class ChestInteract : MonoBehaviour
{
    public GameObject chestUI;

    public GameObject inventoryUI;

    public Animator animator;

    private bool playerNearby;

    private bool opened;

    private ChestLoader chestLoader;

    private void Start()
    {
        chestLoader =
            GetComponent<ChestLoader>();
    }

    private void Update()
    {
        if (!playerNearby)
            return;

        if (opened)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenChest();
        }
    }

    private void OpenChest()
    {
        opened = true;
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.Instance.chestOpen);
        }
        
        if (ChestUIManager.Instance != null)
        {
            ChestUIManager.Instance
                .OpenChest(
                    chestLoader);
        }

        if (chestUI != null)
        {
            chestUI.SetActive(true);
        }

        if (inventoryUI != null)
        {
            inventoryUI.SetActive(true);
        }

        if (animator != null)
        {
            animator.SetBool(
                "Open",
                true);
        }
    }

    private void CloseChest()
    {
        opened = false;
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.Instance.chestClose);
        }
        
        if (ChestUIManager.Instance != null)
        {
            ChestUIManager.Instance
                .CloseChest();
        }

        if (chestUI != null)
        {
            chestUI.SetActive(false);
        }

        if (inventoryUI != null)
        {
            inventoryUI.SetActive(false);
        }

        if (animator != null)
        {
            animator.SetBool(
                "Open",
                false);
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
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;

        CloseChest();
    }
}

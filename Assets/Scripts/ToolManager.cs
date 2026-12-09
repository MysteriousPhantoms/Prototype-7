using UnityEngine;
using UnityEngine.InputSystem;

public class ToolManager : MonoBehaviour
{
    public static ToolManager Instance;

    public ToolType selectedTool = ToolType.None;

    public ToolTier selectedToolTier = ToolTier.None;

    private InventorySlot currentSelectedSlot;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        CheckHotkeys();
    }

    private void CheckHotkeys()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SelectToolbarSlot(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SelectToolbarSlot(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            SelectToolbarSlot(2);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            SelectToolbarSlot(3);

        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            SelectToolbarSlot(4);

        if (Keyboard.current.digit6Key.wasPressedThisFrame)
            SelectToolbarSlot(5);
    }

    private void SelectToolbarSlot(int index)
    {
        InventoryManager inventory =
            InventoryManager.Instance;

        if (inventory == null)
            return;

        if (index < 0 ||
            index >= inventory.toolbarSlots.Length)
            return;

        InventorySlot slot =
            inventory.toolbarSlots[index];

        if (slot == null)
            return;

        if (slot.currentItem == null)
        {
            UnequipTool();
            return;
        }

        SelectTool(
            slot.currentItem.item,
            slot);
    }

    public void SelectTool(
        ItemData item,
        InventorySlot slot)
    {
        if (item == null)
            return;

        if (item.itemType != ItemType.Tool)
            return;

        if (currentSelectedSlot == slot)
        {
            currentSelectedSlot.Deselect();

            currentSelectedSlot = null;

            selectedTool = ToolType.None;
            selectedToolTier = ToolTier.None;

            Debug.Log("Tool Unequipped");

            return;
        }

        if (currentSelectedSlot != null)
        {
            currentSelectedSlot.Deselect();
        }

        currentSelectedSlot = slot;

        currentSelectedSlot.Select();

        selectedTool = item.toolType;

        selectedToolTier = item.toolTier;
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.Instance.toolSelect);
        }

        Debug.Log(
            "Selected Tool: " +
            selectedTool +
            " | Tier: " +
            selectedToolTier);
    }

    public void UnequipTool()
    {
        if (currentSelectedSlot != null)
        {
            currentSelectedSlot.Deselect();

            currentSelectedSlot = null;
        }

        selectedTool = ToolType.None;

        selectedToolTier = ToolTier.None;

        Debug.Log("Tool Unequipped");
    }
}

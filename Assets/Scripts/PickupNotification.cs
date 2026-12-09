using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PickupNotification : MonoBehaviour
{
    public static PickupNotification Instance;

    [Header("UI")]
    public Image itemIcon;
    public TextMeshProUGUI countText;
    public CanvasGroup canvasGroup;

    private Coroutine currentRoutine;

    private ItemData currentItem;

    private int currentCount;

    private void Awake()
    {
        Instance = this;

        canvasGroup.alpha = 0f;
    }

    public void Show(ItemData item)
    {
        if (item == null)
            return;

        if (currentItem == item)
        {
            currentCount++;

            countText.text =
                "x" + currentCount;

            return;
        }

        currentItem = item;

        currentCount = 1;

        itemIcon.sprite =
            item.icon;

        countText.text = "x1";

        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }

        currentRoutine =
            StartCoroutine(
                ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        while (canvasGroup.alpha < 1f)
        {
            canvasGroup.alpha +=
                Time.unscaledDeltaTime * 5f;

            yield return null;
        }

        canvasGroup.alpha = 1f;

        float timer = 1.5f;

        while (timer > 0f)
        {
            timer -= Time.unscaledDeltaTime;

            yield return null;
        }

        while (canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        canvasGroup.alpha = 0f;

        currentItem = null;

        currentCount = 0;
    }
}

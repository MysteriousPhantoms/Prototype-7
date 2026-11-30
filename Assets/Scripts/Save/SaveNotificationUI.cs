using TMPro;
using UnityEngine;
using System.Collections;

public class SaveNotificationUI : MonoBehaviour
{
    public static SaveNotificationUI Instance;

    public CanvasGroup canvasGroup;

    public TextMeshProUGUI messageText;

    private Coroutine currentRoutine;

    private void Awake()
    {
        Instance = this;

        canvasGroup.alpha = 0f;
    }

    public void ShowMessage(string message)
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }

        currentRoutine =
            StartCoroutine(
                ShowRoutine(message));
    }

    private IEnumerator ShowRoutine(
        string message)
    {
        messageText.text =
            message;

        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(2f);

        while (canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -=
                Time.unscaledDeltaTime * 2f;

            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}

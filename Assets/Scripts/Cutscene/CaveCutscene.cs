using System.Collections;
using UnityEngine;

public class CaveCutscene : MonoBehaviour
{
    public static CaveCutscene Instance;

    public GameObject cutscenePanel;
    public CanvasGroup blackFade;

    private void Awake()
    {
        Instance = this;

        cutscenePanel.SetActive(false);

        if (blackFade != null)
            blackFade.alpha = 0f;
    }

    public void Play(
        Transform player,
        Transform destination)
    {
        StartCoroutine(
            PlayRoutine(player, destination));
    }

    private IEnumerator PlayRoutine(
        Transform player,
        Transform destination)
    {
        // Fade to black first
        while (blackFade.alpha < 1f)
        {
            blackFade.alpha +=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 1f;

        // Teleport while fully black
        player.position =
            destination.position;

        // Show artwork
        cutscenePanel.SetActive(true);

        // Reveal artwork
        while (blackFade.alpha > 0f)
        {
            blackFade.alpha -=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 0f;

        // Hold artwork
        yield return new WaitForSecondsRealtime(4f);

        // Fade black back in
        while (blackFade.alpha < 1f)
        {
            blackFade.alpha +=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 1f;

        cutscenePanel.SetActive(false);

        // Return to gameplay
        while (blackFade.alpha > 0f)
        {
            blackFade.alpha -=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 0f;
    }
}

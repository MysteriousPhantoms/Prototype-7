using System.Collections;
using UnityEngine;

public class FlowerCutscene : MonoBehaviour
{
    public static FlowerCutscene Instance;

    public GameObject cutscenePanel;
    public CanvasGroup blackFade;

    private void Awake()
    {
        Instance = this;

        cutscenePanel.SetActive(false);

        if (blackFade != null)
            blackFade.alpha = 0f;
    }

    public void Play()
    {
        StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        while (blackFade.alpha < 1f)
        {
            blackFade.alpha +=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 1f;

        cutscenePanel.SetActive(true);

        while (blackFade.alpha > 0f)
        {
            blackFade.alpha -=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 0f;

        yield return new WaitForSecondsRealtime(4f);

        while (blackFade.alpha < 1f)
        {
            blackFade.alpha +=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 1f;

        cutscenePanel.SetActive(false);

        while (blackFade.alpha > 0f)
        {
            blackFade.alpha -=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 0f;
    }
}

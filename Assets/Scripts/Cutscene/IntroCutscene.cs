using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroCutscene : MonoBehaviour
{
    public static IntroCutscene Instance;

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
        // Fade to black
        while (blackFade.alpha < 1f)
        {
            blackFade.alpha +=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 1f;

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
        yield return new WaitForSecondsRealtime(6f);

        // Fade back to black
        while (blackFade.alpha < 1f)
        {
            blackFade.alpha +=
                Time.unscaledDeltaTime * 3f;

            yield return null;
        }

        blackFade.alpha = 1f;

        // Load game scene while black
        SceneManager.LoadScene("Development");
    }
}

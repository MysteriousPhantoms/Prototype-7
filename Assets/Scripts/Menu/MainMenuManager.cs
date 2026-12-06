using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        if (IntroCutscene.Instance != null)
        {
            IntroCutscene.Instance.Play();
        }
    }

    public void ContinueGame()
    {
        if (SaveManager.Instance == null)
            return;

        if (!SaveManager.Instance.SaveExists())
        {
            if (SaveNotificationUI.Instance != null)
            {
                SaveNotificationUI.Instance
                    .ShowMessage("No Save Found");
            }

            return;
        }

        SaveManager.LoadingFromSave = true;

        SceneManager.LoadScene(
            "Development");
    }

    public void ClearSave()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.DeleteSave();
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

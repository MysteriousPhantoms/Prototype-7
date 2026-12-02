using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.DeleteSave();
        }

        SceneManager.LoadScene(
            "Development");
    }

    public void ContinueGame()
    {
        string savePath =
            Application.persistentDataPath +
            "/save.json";

        if (!File.Exists(savePath))
        {
            Debug.Log(
                "No Save Found");

            return;
        }

        SaveData data =
            JsonUtility.FromJson<SaveData>(
                File.ReadAllText(savePath));

        SaveManager.LoadingFromSave = true;

        SceneManager.LoadScene(
            data.currentScene);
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

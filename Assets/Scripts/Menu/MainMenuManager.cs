using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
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
            Debug.Log("No Save Found");
            return;
        }

        SaveData data =
            JsonUtility.FromJson<SaveData>(
                File.ReadAllText(savePath));

        SceneManager.LoadScene(
            data.currentScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

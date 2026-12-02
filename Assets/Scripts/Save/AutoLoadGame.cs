using UnityEngine;
using System.Collections;

public class AutoLoadGame : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(0.2f);

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.LoadGame();
        }

        SaveManager.LoadingFromSave = false;

        Destroy(gameObject);
    }
}

using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Harvest")]
    public AudioClip treeHit;
    public AudioClip treeBreak;

    public AudioClip rockHit;
    public AudioClip rockBreak;

    [Header("Inventory")]
    public AudioClip itemPickup;
    public AudioClip petalPickup;

    public AudioClip toolSelect;

    [Header("Chest")]
    public AudioClip chestOpen;
    public AudioClip chestClose;

    [Header("World")]
    public AudioClip flowerSpawn;
    public AudioClip bridgeBuild;
    public AudioClip upgradeSuccess;

    [Header("UI")]
    public AudioClip buttonClick;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Play(AudioClip clip)
    {
        if (clip == null)
            return;

        if (sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }
}

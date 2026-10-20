using UnityEngine;

public class PersistentMusicManager : MonoBehaviour
{
    private static PersistentMusicManager instance;

    void Awake()
    {
        // Enforces singleton pattern to prevent duplicate music players on scene reloads.
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && !audioSource.isPlaying)
        {
            // Configures the audio source to loop continuously across scenes.
            audioSource.loop = true;
            audioSource.Play();
            Debug.Log("PersistentMusicManager: Audio track initialized successfully.");
        }
    }
}



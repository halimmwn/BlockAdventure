using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    private AudioSource backgroundMusic;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Agar musik tidak mati saat pindah scene
            backgroundMusic = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Load pengaturan suara (1 = On, 0 = Off). Default adalah On.
        int soundStatus = PlayerPrefs.GetInt("Muted", 1);
        SetMusic(soundStatus == 1);
    }

    public void ToggleMusic()
    {
        bool isMuted = PlayerPrefs.GetInt("Muted", 1) == 0;
        SetMusic(isMuted); // Jika sebelumnya mute (0), maka aktifkan (1)
    }

    private void SetMusic(bool active)
    {
        if (active)
        {
            backgroundMusic.mute = false;
            PlayerPrefs.SetInt("Muted", 1);
        }
        else
        {
            backgroundMusic.mute = true;
            PlayerPrefs.SetInt("Muted", 0);
        }
    }

    public bool IsMusicActive()
    {
        return PlayerPrefs.GetInt("Muted", 1) == 1;
    }
}
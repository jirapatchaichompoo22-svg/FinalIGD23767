
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Background Music")]
    public AudioSource musicSource;
    public AudioClip backgroundMusic;

    private void Awake()
    {
        // ป้องกัน AudioManager ซ้ำ
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // ไม่ให้ถูกทำลายเมื่อเปลี่ยน Scene
        DontDestroyOnLoad(gameObject);

        // เล่นเพลง
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
}

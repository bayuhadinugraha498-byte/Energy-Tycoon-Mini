using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Aset Tombol Volume (On / Off)")]
    public Image volumeIconImage;
    public Sprite volumeOnSprite;
    public Sprite volumeOffSprite;

    private bool isMuted = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
        ApplyAudioState();
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudioState();
    }

    private void ApplyAudioState()
    {
        AudioListener.volume = isMuted ? 0f : 1f;

        if (volumeIconImage == null) return;

        if (isMuted && volumeOffSprite != null)
            volumeIconImage.sprite = volumeOffSprite;
        else if (!isMuted && volumeOnSprite != null)
            volumeIconImage.sprite = volumeOnSprite;
    }
}
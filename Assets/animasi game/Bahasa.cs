using UnityEngine;
using UnityEngine.UI;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    [Header("Komponen Image Tombol")]
    public Image languageToggleImage;

    [Header("Sprite Gabungan Bahasa")]
    public Sprite bahasaIndonesiaSprite; // Gambar "BAHASA" + "INDONESIA"
    public Sprite languageEnglishSprite; // Gambar "LANGUAGE" + "ENGLISH"

    // false = Indonesia (default), true = English
    private bool isEnglish = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        // Memuat bahasa terakhir yang disimpan (0 = Indonesia, 1 = English)
        isEnglish = PlayerPrefs.GetInt("IsEnglish", 0) == 1;
        UpdateLanguageUI();
    }

    public void ToggleLanguage()
    {
        isEnglish = !isEnglish;
        PlayerPrefs.SetInt("IsEnglish", isEnglish ? 1 : 0);
        PlayerPrefs.Save();
        UpdateLanguageUI();
    }

    private void UpdateLanguageUI()
    {
        if (languageToggleImage != null)
        {
            languageToggleImage.sprite = isEnglish ? languageEnglishSprite : bahasaIndonesiaSprite;
        }
    }

    public bool IsEnglish()
    {
        return isEnglish;
    }
}
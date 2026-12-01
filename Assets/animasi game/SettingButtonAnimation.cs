using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SettingButtonAnimation : MonoBehaviour
{
    [Header("Pengaturan UI & Background")]
    public Image backgroundImage;          // Tarik LobbyBackground dari Hierarchy
    public Sprite settingsBackgroundSprite; // Tarik Sprite background setting/blueprint dari Assets
    public GameObject playButton;          // Tarik PlayButton dari Hierarchy

    [Header("Pengaturan Animasi")]
    public float animDuration = 0.35f;

    private Vector3 originalScale;
    private Button settingButton;

    private void Awake()
    {
        originalScale = transform.localScale;
        settingButton = GetComponent<Button>();
    }

    public void OnClickSetting()
    {
        if (settingButton != null) settingButton.interactable = false;

        // 1. Sembunyikan tombol Play
        if (playButton != null)
        {
            playButton.SetActive(false);
        }

        // 2. Ubah background ke tampilan setting
        if (backgroundImage != null && settingsBackgroundSprite != null)
        {
            backgroundImage.sprite = settingsBackgroundSprite;
        }

        // 3. Animasi tombol Setting mengecil lalu hilang
        StartCoroutine(AnimateOut());
    }

    private IEnumerator AnimateOut()
    {
        float timer = 0f;
        Vector3 startScale = transform.localScale;

        while (timer < animDuration)
        {
            timer += Time.deltaTime;
            float t = timer / animDuration;

            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        transform.localScale = Vector3.zero;
        gameObject.SetActive(false);
    }
}
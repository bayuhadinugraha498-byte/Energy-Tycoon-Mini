using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayButtonAnimation : MonoBehaviour
{
    [Header("Pengaturan UI & Background")]
    public Image backgroundImage;       // Tarik LobbyBackground dari Hierarchy
    public Sprite newBackgroundSprite; // Tarik Sprite malam dari Assets
    public GameObject settingButton;   // Tarik objek Button (setting) dari Hierarchy

    [Header("Pengaturan Animasi")]
    public float animDuration = 0.35f;   // Durasi tombol mengecil

    private Vector3 originalScale;
    private Button playButton;

    private void Awake()
    {
        originalScale = transform.localScale;
        playButton = GetComponent<Button>();
    }

    private void OnEnable()
    {
        StartCoroutine(AnimateIn());
    }

    public void OnClickPlay()
    {
        if (playButton != null) playButton.interactable = false;

        // 1. Sembunyikan tombol setting
        if (settingButton != null)
        {
            settingButton.SetActive(false);
        }

        // 2. Ubah background ke mode malam (akan bertahan terus)
        if (backgroundImage != null && newBackgroundSprite != null)
        {
            backgroundImage.sprite = newBackgroundSprite;
        }

        // 3. Jalankan animasi tombol Play mengecil sampai hilang
        StartCoroutine(AnimateOut());
    }

    private IEnumerator AnimateIn()
    {
        transform.localScale = Vector3.zero;
        float timer = 0f;

        while (timer < animDuration)
        {
            timer += Time.deltaTime;
            float t = timer / animDuration;

            float bounce = Mathf.Sin(t * Mathf.PI * 0.75f) * 1.15f;
            if (t > 0.75f) bounce = Mathf.Lerp(1.15f, 1f, (t - 0.75f) / 0.25f);

            transform.localScale = originalScale * bounce;
            yield return null;
        }

        transform.localScale = originalScale;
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
        gameObject.SetActive(false); // Sembunyikan objek tombol Play
    }
}
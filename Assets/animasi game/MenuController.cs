using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("Background Utama")]
    public Image backgroundImage;
    public Sprite lobbySprite;
    public Sprite playSprite;
    public Sprite settingSprite;

    [Header("Tombol Navigasi")]
    public GameObject playButton;
    public GameObject settingButton;
    public GameObject backButton;

    [Header("Isi Menu Setting")]
    public GameObject settingPanel;

    [Header("Pengaturan Animasi")]
    public float animDuration = 0.25f;

    private Vector3 playOriginalScale;
    private Vector3 settingOriginalScale;
    private Vector3 backOriginalScale;
    private bool isTransitioning = false;

    void Awake()
    {
        if (playButton != null) playOriginalScale = playButton.transform.localScale;
        if (settingButton != null) settingOriginalScale = settingButton.transform.localScale;
        if (backButton != null) backOriginalScale = backButton.transform.localScale;
    }

    void Start()
    {
        if (backgroundImage != null && lobbySprite != null)
            backgroundImage.sprite = lobbySprite;

        if (backButton != null) backButton.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);

        if (playButton != null)
        {
            playButton.SetActive(true);
            StartCoroutine(AnimatePopIn(playButton.transform, playOriginalScale));
        }

        if (settingButton != null)
        {
            settingButton.SetActive(true);
            StartCoroutine(AnimatePopIn(settingButton.transform, settingOriginalScale));
        }
    }

    public void OpenPlay()
    {
        if (isTransitioning) return;
        StartCoroutine(SwitchScreen(playSprite, showLobbyButtons: false, showBackButton: true, showSettingPanel: false));
    }

    public void OpenSetting()
    {
        if (isTransitioning) return;
        StartCoroutine(SwitchScreen(settingSprite, showLobbyButtons: false, showBackButton: true, showSettingPanel: true));
    }

    public void BackToLobby()
    {
        if (isTransitioning) return;
        StartCoroutine(SwitchScreen(lobbySprite, showLobbyButtons: true, showBackButton: false, showSettingPanel: false));
    }

    private IEnumerator SwitchScreen(Sprite targetSprite, bool showLobbyButtons, bool showBackButton, bool showSettingPanel)
    {
        isTransitioning = true;

        if (!showLobbyButtons)
        {
            if (playButton != null && playButton.activeSelf)
                StartCoroutine(AnimateShrinkOut(playButton.transform));
            if (settingButton != null && settingButton.activeSelf)
                StartCoroutine(AnimateShrinkOut(settingButton.transform));
        }
        else
        {
            if (backButton != null && backButton.activeSelf)
                StartCoroutine(AnimateShrinkOut(backButton.transform));
        }

        yield return new WaitForSeconds(animDuration);

        if (backgroundImage != null && targetSprite != null)
            backgroundImage.sprite = targetSprite;

        if (playButton != null)
        {
            playButton.SetActive(showLobbyButtons);
            if (showLobbyButtons)
                StartCoroutine(AnimatePopIn(playButton.transform, playOriginalScale));
        }

        if (settingButton != null)
        {
            settingButton.SetActive(showLobbyButtons);
            if (showLobbyButtons)
                StartCoroutine(AnimatePopIn(settingButton.transform, settingOriginalScale));
        }

        if (backButton != null)
        {
            backButton.SetActive(showBackButton);
            if (showBackButton)
                StartCoroutine(AnimatePopIn(backButton.transform, backOriginalScale));
        }

        if (settingPanel != null)
            settingPanel.SetActive(showSettingPanel);

        isTransitioning = false;
    }

    private IEnumerator AnimatePopIn(Transform target, Vector3 originalScale)
    {
        target.localScale = Vector3.zero;
        float timer = 0f;

        while (timer < animDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / animDuration);

            float bounce = Mathf.Sin(t * Mathf.PI * 0.75f) * 1.15f;
            if (t > 0.75f) bounce = Mathf.Lerp(1.15f, 1f, (t - 0.75f) / 0.25f);

            target.localScale = originalScale * bounce;
            yield return null;
        }

        target.localScale = originalScale;
    }

    private IEnumerator AnimateShrinkOut(Transform target)
    {
        Vector3 startScale = target.localScale;
        float timer = 0f;

        while (timer < animDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / animDuration);

            target.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        target.localScale = Vector3.zero;
    }
}
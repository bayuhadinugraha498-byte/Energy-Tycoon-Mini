
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MissionManager : MonoBehaviour
{
    [Header("BUILDING MANAGER")]
    public BuildingManager buildingManager;

    [Header("MISSION PANEL")]
    public RectTransform missionPanel;

    [Header("MISSION TEXT")]
    public TMP_Text missionText;
    public TMP_Text targetText;
    public TMP_Text timerText;
    public TMP_Text progressText;
    public TMP_Text statusText;

    [Header("WIN PANEL")]
    public GameObject winPanel;
    public TMP_Text winMessageText;

    [Header("LOSE PANEL")]
    public GameObject losePanel;
    public TMP_Text loseMessageText;

    [Header("LEVEL SETTINGS")]
    public string nextLevelSceneName = "Level3";

    [Header("MISSION SETTINGS")]
    public float timeLimit = 60f;
    public float targetPercentage = 40f;

    private float remainingTime;
    private bool gameEnded = false;

    void Start()
    {
        Time.timeScale = 1f;

        remainingTime = timeLimit;
        gameEnded = false;

        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        SetupMissionUI();
        UpdateMission();
    }

    void Update()
    {
        if (gameEnded || buildingManager == null)
            return;

        // Menghitung energi bersih
        float cleanEnergy =
            buildingManager.solarCount *
            buildingManager.solarEnergy;

        float totalEnergy =
            buildingManager.coalEnergy + cleanEnergy;

        float percentage = totalEnergy > 0
            ? (cleanEnergy / totalEnergy) * 100f
            : 0f;

        // Menghitung waktu
        remainingTime -= Time.deltaTime;

        if (remainingTime < 0)
            remainingTime = 0;

        UpdateMissionUI(percentage);

        // Kondisi menang
        if (percentage >= targetPercentage)
        {
            WinGame();
            return;
        }

        // Kondisi kalah
        if (remainingTime <= 0)
        {
            LoseGame();
        }
    }

    // =================================
    // MENGATUR POSISI PANEL MISI
    // =================================

    void SetupMissionUI()
    {
        if (missionPanel != null)
        {
            // Anchor kiri bawah
            missionPanel.anchorMin = new Vector2(0, 0);
            missionPanel.anchorMax = new Vector2(0, 0);

            // Pivot kiri bawah
            missionPanel.pivot = new Vector2(0, 0);

            // Jarak dari kiri dan bawah
            missionPanel.anchoredPosition =
                new Vector2(20, 20);

            // Ukuran panel
            missionPanel.sizeDelta =
                new Vector2(560, 260);
        }

        // Posisi teks di dalam panel
        SetupText(missionText, 20, -20, 520, 42, 34);
        SetupText(targetText, 20, -68, 520, 42, 32);
        SetupText(timerText, 20, -116, 520, 42, 32);
        SetupText(progressText, 20, -164, 520, 42, 32);
        SetupText(statusText, 20, -212, 520, 42, 28);

        if (missionText != null)
            missionText.text = "Misi: Transisi Energi Bersih";

        if (targetText != null)
        {
            targetText.text =
                "Target: " + targetPercentage +
                "% Energi Bersih";
        }
    }

    // =================================
    // MENGATUR TEXT
    // =================================

    void SetupText(
        TMP_Text text,
        float x,
        float y,
        float width,
        float height,
        float fontSize)
    {
        if (text == null)
            return;

        RectTransform rect = text.rectTransform;

        // Anchor teks kiri atas panel
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);

        rect.anchoredPosition =
            new Vector2(x, y);

        rect.sizeDelta =
            new Vector2(width, height);

        text.fontSize = fontSize;
        text.enableAutoSizing = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.alignment = TextAlignmentOptions.MidlineLeft;
    }

    // =================================
    // UPDATE MISI
    // =================================

    void UpdateMission()
    {
        if (statusText != null)
        {
            statusText.text =
                "Krisis energi! Tingkatkan energi bersih!";

            statusText.color = Color.white;
        }
    }

    // =================================
    // UPDATE TAMPILAN MISI
    // =================================

    void UpdateMissionUI(float percentage)
    {
        if (timerText != null)
        {
            timerText.text =
                "Waktu: " +
                Mathf.CeilToInt(remainingTime);
        }

        if (progressText != null)
        {
            progressText.text =
                "Progres: " +
                percentage.ToString("F0") + "%";

            progressText.color = Color.green;
        }

        if (statusText != null)
        {
            if (percentage >= targetPercentage)
            {
                statusText.text = "Target energi tercapai!";
                statusText.color = Color.green;
            }
            else if (remainingTime <= 10)
            {
                statusText.text = "Waktu hampir habis!";
                statusText.color = Color.red;
            }
            else
            {
                statusText.text = "Ayo bangun panel surya!";
                statusText.color = Color.white;
            }
        }
    }

    // =================================
    // KONDISI MENANG
    // =================================

    void WinGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (winPanel != null)
            winPanel.SetActive(true);

        if (losePanel != null)
            losePanel.SetActive(false);

        if (winMessageText != null)
        {
            winMessageText.text =
                "Selamat! Kamu berhasil melakukan " +
                "transisi energi bersih!";
        }

        Time.timeScale = 0f;

        Debug.Log("MISI BERHASIL!");
    }

    // =================================
    // KONDISI KALAH
    // =================================

    void LoseGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (losePanel != null)
            losePanel.SetActive(true);

        if (winPanel != null)
            winPanel.SetActive(false);

        if (loseMessageText != null)
        {
            loseMessageText.text =
                "Waktu habis! Energi bersih belum mencapai target.";
        }

        Time.timeScale = 0f;

        Debug.Log("MISI GAGAL!");
    }

    // =================================
    // NEXT LEVEL
    // =================================


    public void LoadNextLevel()
    {
        if (string.IsNullOrWhiteSpace(nextLevelSceneName) ||
            nextLevelSceneName.Trim().Equals("None",
            System.StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError("Nama scene belum diisi!");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevelSceneName.Trim());
    }


    // =================================
    // COBA LAGI
    // =================================

    public void RestartGame()
    {
        Debug.Log("TOMBOL COBA LAGI DIKLIK!");

        Time.timeScale = 1f;

        string currentScene =
            SceneManager.GetActiveScene().name;

        SceneManager.LoadScene(currentScene);
    }
}







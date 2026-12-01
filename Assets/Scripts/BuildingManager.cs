
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class BuildingManager : MonoBehaviour
{
    [Header("PREFAB")]
    public GameObject solarPrefab;

    [Header("UI TEXT")]
    public TMP_Text moneyText;
    public TMP_Text energyText;
    public TMP_Text cleanEnergyText;
    public TMP_Text buildingText;
    public TMP_Text pollutionText;

    [Header("UI ICON")]
    public Image pollutionIcon;

    [Header("COIN SETTINGS")]
    public int money = 300;
    public int solarPrice = 10;

    [Header("ENERGY SETTINGS")]
    public float coalEnergy = 30f;
    public float solarEnergy = 15f;

    [Header("BUILDING DATA")]
    public int solarCount = 0;

    [Header("POLLUTION SETTINGS")]
    public float initialPollution = 72f;
    public float pollutionReduction = 8f;

    [Header("COAL SMOKE")]
    public ParticleSystem coalSmoke;
    public float maxSmokeEmission = 12f;

    private bool placingSolar = false;

    void Start()
    {
        // Menjalankan sistem asap
        if (coalSmoke != null)
        {
            coalSmoke.Play();
        }

        UpdateUI();
    }

    void Update()
    {
        if (!placingSolar)
            return;

        // Klik kiri untuk membangun panel surya
        if (Input.GetMouseButtonDown(0))
        {
            // Mencegah klik pada UI
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (solarPrefab == null)
            {
                Debug.LogWarning("Solar Prefab belum dipasang!");
                return;
            }

            if (Camera.main == null)
            {
                Debug.LogWarning("Main Camera tidak ditemukan!");
                return;
            }

            // Mengambil posisi mouse
            Vector3 mousePosition = Input.mousePosition;

            float cameraDistance =
                Mathf.Abs(Camera.main.transform.position.z);

            Vector3 position =
                Camera.main.ScreenToWorldPoint(
                    new Vector3(
                        mousePosition.x,
                        mousePosition.y,
                        cameraDistance
                    )
                );

            position.z = 0f;

            // Membuat panel surya
            Instantiate(
                solarPrefab,
                position,
                Quaternion.identity
            );

            // Mengurangi coin
            money -= solarPrice;

            // Menambah jumlah panel
            solarCount++;

            placingSolar = false;

            // Memperbarui UI dan asap
            UpdateUI();

            Debug.Log("Panel surya berhasil dibangun!");
        }

        // Klik kanan untuk membatalkan
        if (Input.GetMouseButtonDown(1))
        {
            placingSolar = false;
            Debug.Log("Pembangunan dibatalkan!");
        }
    }

    // MEMBELI PANEL SURYA
    public void BuySolar()
    {
        if (placingSolar)
        {
            Debug.Log("Selesaikan pembangunan sebelumnya!");
            return;
        }

        if (solarPrefab == null)
        {
            Debug.LogWarning("Solar Prefab belum dipasang!");
            return;
        }

        if (money >= solarPrice)
        {
            placingSolar = true;

            Debug.Log(
                "Klik area map untuk membangun panel surya!"
            );
        }
        else
        {
            Debug.Log("Coin tidak cukup!");
        }
    }

    // UPDATE SEMUA UI DAN POLUSI
    void UpdateUI()
    {
        // Menghitung energi bersih
        float cleanEnergy = solarCount * solarEnergy;

        // Menghitung total energi
        float totalEnergy = coalEnergy + cleanEnergy;

        // Menghitung persentase energi bersih
        float cleanPercentage = totalEnergy > 0
            ? (cleanEnergy / totalEnergy) * 100f
            : 0f;

        // Menghitung tingkat polusi
        float pollution = Mathf.Clamp(
            initialPollution -
            (solarCount * pollutionReduction),
            0f,
            100f
        );

        // UPDATE COIN
        if (moneyText != null)
        {
            moneyText.text = money.ToString();
        }

        // UPDATE ENERGI
        if (energyText != null)
        {
            energyText.text =
                totalEnergy.ToString("F0") + " MW";
        }

        // UPDATE ENERGI BERSIH
        if (cleanEnergyText != null)
        {
            cleanEnergyText.text =
                cleanPercentage.ToString("F0") + "%";
        }

        // UPDATE JUMLAH PANEL SURYA
        if (buildingText != null)
        {
            buildingText.text =
                solarCount.ToString();
        }

        // UPDATE LOGO POLUSI
        if (pollutionIcon != null)
        {
            pollutionIcon.enabled = true;
        }

        // UPDATE ANGKA DAN WARNA POLUSI
        if (pollutionText != null)
        {
            pollutionText.text =
                pollution.ToString("F0") + "%";

            if (pollution >= 70f)
            {
                pollutionText.color = Color.red;
            }
            else if (pollution >= 40f)
            {
                pollutionText.color =
                    new Color(1f, 0.65f, 0f);
            }
            else
            {
                pollutionText.color = Color.green;
            }
        }

        // UPDATE JUMLAH ASAP BATU BARA
        UpdateCoalSmoke(pollution);
    }

    // SISTEM ASAP BATU BARA
    void UpdateCoalSmoke(float pollution)
    {
        if (coalSmoke == null)
        {
            Debug.LogWarning(
                "Coal Smoke belum dihubungkan!"
            );
            return;
        }

        // Mengambil pengaturan Emission
        var emission = coalSmoke.emission;

        // Menghitung jumlah asap berdasarkan polusi
        float smokeAmount =
            (pollution / 100f) * maxSmokeEmission;

        // Mengatur jumlah partikel asap
        emission.rateOverTime =
            new ParticleSystem.MinMaxCurve(smokeAmount);

        // Memastikan Particle System aktif
        if (!coalSmoke.isPlaying)
        {
            coalSmoke.Play();
        }
    }
}








using UnityEngine;

public class CityGrowthManager : MonoBehaviour
{
    [Header("TAHAPAN KOTA")]
    public GameObject kotaTahap1;
    public GameObject kotaTahap2;
    public GameObject kotaTahap3;

    [Header("ENERGI BERSIH")]
    [Range(0, 100)]
    public float energiBersih = 0f;

    void Start()
    {
        UpdateKota();
    }

    public void UpdateKota()
    {
        // Matikan semua kota
        if (kotaTahap1 != null)
            kotaTahap1.SetActive(false);

        if (kotaTahap2 != null)
            kotaTahap2.SetActive(false);

        if (kotaTahap3 != null)
            kotaTahap3.SetActive(false);

        // Aktifkan kota sesuai energi bersih
        if (energiBersih < 40f)
        {
            AktifkanKota(kotaTahap1);
        }
        else if (energiBersih < 60f)
        {
            AktifkanKota(kotaTahap2);
        }
        else
        {
            AktifkanKota(kotaTahap3);
        }
    }

    void AktifkanKota(GameObject kota)
    {
        if (kota != null)
            kota.SetActive(true);
    }

    public void SetEnergiBersih(float nilai)
    {
        energiBersih = Mathf.Clamp(nilai, 0f, 100f);
        UpdateKota();
    }
}



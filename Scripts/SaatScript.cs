using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SaatScript : MonoBehaviour
{
    public float toplamSaniye = 28800;
    public float zamanHizi = 240f;
    public TextMeshProUGUI saatDurumu;
    public Light gunes;
    public GunDurumu gunDurumu;
    public TextMeshProUGUI gunDurumuYazisi;
    public int saat;
    void Start()
    {
        
    }
    void Update()
    {
        saat = saatHesaplayici(saat);
        gunDurumuHesaplayici(saat);
        GunDurumuYazdirici();
    }
    public enum GunDurumu
    {
        Sabah, Oglen, OglendenSonra, Gece
    }
    public int saatHesaplayici(int saat)
    {
        float gunYuzdesi = (toplamSaniye % 86400f )/ 86400f;
        float gunesAcisi = gunYuzdesi * 360f;
        gunes.transform.rotation = Quaternion.Euler(gunesAcisi - 100f, 0f, 0f);
        toplamSaniye += Time.deltaTime * zamanHizi;
        int toplamDakika = Mathf.FloorToInt(toplamSaniye / 60);
        saat = Mathf.FloorToInt(toplamDakika / 60) % 24;
        int dakika = toplamDakika % 60;
        saatDurumu.text = $"{saat:00}:{dakika:00}";
        return saat;
    }
    public void gunDurumuHesaplayici(int saat)
    {
        if (saat >= 6 && saat < 12)
        {
            gunDurumu = GunDurumu.Sabah;
        }
        else if (saat >= 12 && saat < 16)
        {
            gunDurumu = GunDurumu.Oglen;
        }
        else if (saat >= 16 && saat < 19)
        {
            gunDurumu = GunDurumu.OglendenSonra;
        }
        else
        {
            gunDurumu = GunDurumu.Gece;
        }
    }
    public void GunDurumuYazdirici()
    {
        switch (gunDurumu)
        {
            case GunDurumu.Oglen:
                gunDurumuYazisi.text = "Gün Durumu: Öğlen";
                break;
            case GunDurumu.OglendenSonra:
                gunDurumuYazisi.text = "Gün Durumu: Öğlenden Sonra";
                break;
            default:
                gunDurumuYazisi.text = "Gün Durumu: " + gunDurumu;
                break;
        }
    }
}

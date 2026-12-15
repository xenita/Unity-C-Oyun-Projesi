using TMPro;
using UnityEngine;

public class SicaklikScript : MonoBehaviour
{
    public float sicaklik = 30f;
    public TextMeshProUGUI sicaklikYazisi;
    public int alandaMi;
    SaatScript saat;
    public TextMeshProUGUI durumYazisi;
    public SicaklikDurumu sicaklikDurumu;
    FirinScript firin;
    void Start()
    {
        saat = FindAnyObjectByType<SaatScript>();
        firin = FindAnyObjectByType<FirinScript>();
    }
    void Update()
    {
        sicaklikAyari();
        sicaklikDurumcusu();
        sicaklikYazdirici();
    }
    public enum SicaklikDurumu
    {
        Normal, Usuyor, Hipotermi, Kritik, Olumcul
    }
    public void sicaklikAyari()
    {
        if (alandaMi > 0 && firin.yakit_durumu >= 10) sicaklik += Time.deltaTime;
        else if (alandaMi > 0 && firin.yakit_durumu <= 10 && saat.gunDurumu == SaatScript.GunDurumu.Gece) sicaklik -= Time.deltaTime * 0.05f;
        else if (alandaMi > 0 && firin.yakit_durumu <= 0 && saat.gunDurumu == SaatScript.GunDurumu.Gece) sicaklik -= Time.deltaTime * 0.50f;
        else if(alandaMi > 0 && firin.yakit_durumu <= 0 && saat.gunDurumu != SaatScript.GunDurumu.Gece) sicaklik -= Time.deltaTime * 0.05f;
        else if (alandaMi <= 0 && saat.gunDurumu == SaatScript.GunDurumu.Gece) sicaklik -= Time.deltaTime * 1.5f;
        else if (alandaMi <= 0 && saat.gunDurumu == SaatScript.GunDurumu.OglendenSonra) sicaklik -= Time.deltaTime * 0.10f;
        else sicaklik -= Time.deltaTime * 0.05f;
        if (sicaklik > 37) sicaklik = 37;
    }
    public void sicaklikDurumcusu()
    {
        if (sicaklik < 26) sicaklikDurumu = SicaklikDurumu.Olumcul;
        else if (sicaklik < 28) sicaklikDurumu = SicaklikDurumu.Kritik;
        else if (sicaklik < 32) sicaklikDurumu = SicaklikDurumu.Hipotermi;
        else if (sicaklik < 35) sicaklikDurumu = SicaklikDurumu.Usuyor;
        else if (sicaklik >= 35) sicaklikDurumu = SicaklikDurumu.Normal;
    }
    public void sicaklikYazdirici()
    {
        sicaklikYazisi.text = "Sıcaklık: " + Mathf.FloorToInt(sicaklik);
        switch (sicaklikDurumu)
        {
            case SicaklikDurumu.Usuyor:
                durumYazisi.text = "Durum: Üşüyor";
                break;
            case SicaklikDurumu.Olumcul:
                durumYazisi.text = "Durum: Ölümcül";
                break;
            default:
                durumYazisi.text = "Durum: " + sicaklikDurumu;
                break;
        }
    }
}

using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class EnvanterSlot
{
    public Esya esya;
    public int miktar;
}
public class EnvanterScript : MonoBehaviour
{
    public List<EnvanterSlot> envanter = new List<EnvanterSlot>();
    public List<TextMeshProUGUI> slotYazilari;
    public int aktifSlot = 0;

    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            EnvanterSlot yeniSlot = new EnvanterSlot();
            envanter.Add(yeniSlot);
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) aktifSlot = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2)) aktifSlot = 1;
        if (Input.GetKeyDown(KeyCode.Alpha3)) aktifSlot = 2;
        if (envanter[aktifSlot].miktar == 0) envanter[aktifSlot].esya = null;
        for (int i = 0; i < envanter.Count; i++)
        {
            if (envanter[i].esya == null)
            {
                slotYazilari[i].text = "Boş";
            }
            else
            {
                slotYazilari[i].text = envanter[i].miktar + " Adet " + envanter[i].esya.isim;
            }
            if(i == aktifSlot)
            {
                slotYazilari[i].color = Color.green;
            }
            else
            {
                slotYazilari[i].color = Color.white;
            }
        }
    }
    public bool BosYerBulucu(Esya gelenEsya)
    {
        for (int i = 0; i < envanter.Count; i++)
        {
            if (envanter[i].esya == gelenEsya)
            {
                if (envanter[i].miktar >= gelenEsya.maxStack)
                {
                    return false;
                }
                envanter[i].miktar++;
                return true;
            }
        }
        for (int i = 0; i < envanter.Count; i++)
        {
                if (envanter[i].esya == null)
                {
                    envanter[i].esya = gelenEsya;
                    envanter[i].miktar = 1;
                    return true;
                }
        }
        return false;
    }
}


using UnityEngine;

public class IsinmaCikis : MonoBehaviour
{
    SicaklikScript sicaklik;
    void Start()
    {
        sicaklik = FindAnyObjectByType<SicaklikScript>();
    }
    public void OnTriggerEnter(Collider other)
    {
        sicaklik.alandaMi = 0;
    }
    public void OnTriggerExit(Collider other)
    {
        sicaklik.alandaMi = 0;
    }
}

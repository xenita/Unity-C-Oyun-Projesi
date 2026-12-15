using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsinmaAlani : MonoBehaviour
{
    SicaklikScript sicaklik;
    void Start()
    {
        sicaklik = FindAnyObjectByType<SicaklikScript>();
    }
 
    public void OnTriggerEnter(Collider other)
    {
        sicaklik.alandaMi = 1;
    }
    public void OnTriggerExit(Collider other)
    {
       sicaklik.alandaMi = 0;
    }
}

using UnityEngine;
using TMPro;

public class FirinScript : MonoBehaviour
{
    public float yakit_durumu = 100;
    public TextMeshProUGUI yakitYazisi;
    void Update()
    {
        YakitiTuket();
        YakitiSinirla();
        YakitiYazdir();
    }
    void YakitiTuket()
    {
        yakit_durumu -= Time.deltaTime * 0.10f;
    }
    void YakitiSinirla()
    {
        if (yakit_durumu > 100) yakit_durumu = 100;
        if (yakit_durumu <= 0)
        {
            yakitYazisi.text = "Yakıt: 0";
            yakit_durumu = 0;
        }
    }
    void YakitiYazdir()
    {
        yakitYazisi.text = "Yakıt: " + Mathf.FloorToInt(yakit_durumu);
    }

}

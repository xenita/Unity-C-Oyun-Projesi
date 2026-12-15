using UnityEngine;
using Unity.Cinemachine;
public class EtkilesimScript : MonoBehaviour
{
    KarakterKontrol karakter;
    FirinScript firin;
    EnvanterScript envanter;
    KapiScript kapi;
    Kapi2Script kapi2;
    [SerializeField] CinemachineCamera camera1;
    [SerializeField] CinemachineCamera camera2;
    void Start()
    {
        karakter = GetComponentInParent<KarakterKontrol>();
        firin = FindAnyObjectByType<FirinScript>();
        envanter = FindAnyObjectByType<EnvanterScript>();
        kapi = FindAnyObjectByType<KapiScript>();
        kapi2 = FindAnyObjectByType<Kapi2Script>();
    }
    void Update()
    {
        EnvanterSlot slot = envanter.envanter[envanter.aktifSlot];
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        karakter.nisangah.color = Color.white;
        if (Physics.Raycast(ray, out hit, 2f))
        {
            Debug.Log(hit.collider.gameObject.name);
            if (Input.GetKeyDown(KeyCode.G) && slot.esya != null && slot.miktar > 0)
            {
                Vector3 birakmanoktasi = hit.point + new Vector3(0, 0.1f, 0);
                Instantiate(slot.esya.prefab, birakmanoktasi, Quaternion.Euler(0, 0, 0)); 
                slot.miktar--;
            }
                if (hit.collider.CompareTag("Firin") || hit.collider.CompareTag("Odun") || hit.collider.CompareTag("Dal") || hit.collider.CompareTag("Kapi") || hit.collider.CompareTag("Kapi2")) karakter.nisangah.color = Color.blue;
            if (Input.GetKeyDown(KeyCode.E))
            {

                if (hit.collider.TryGetComponent<EsyaOzellikleri>(out EsyaOzellikleri esyaOzellikleri))
                {
                    if (envanter.BosYerBulucu(esyaOzellikleri.esya))
                    {
                        Destroy(hit.collider.gameObject);
                    }
                }
                if (hit.collider.CompareTag("Firin"))
                {
                    if (slot.miktar > 0 && slot.esya != null)
                    {
                        firin.yakit_durumu += slot.esya.yakitDegeri;
                        slot.miktar--;
                    }
                }
                if (hit.collider.CompareTag("Kapi"))
                {
                    karakter.Isinlan(new Vector3(kapi.konumX, kapi.konumY, kapi.konumZ));
                }
                if (hit.collider.CompareTag("Kapi2"))
                {
                    karakter.Isinlan(new Vector3(kapi2.konum2X, kapi2.konum2Y, kapi2.konum2Z));
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (camera1.Priority.Value > camera2.Priority.Value)
            {
                camera1.Priority = 10;
                camera2.Priority = 20;
                karakter.kamera = camera2.transform;
            }
            else
            {
                camera1.Priority = 20;
                camera2.Priority = 10;
                karakter.kamera = camera1.transform;
            }
        }
    }
}



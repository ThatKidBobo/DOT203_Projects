using UnityEngine;

public class SilahSistemi : MonoBehaviour
{
    [Header("Silah Ayarlarý")]
    [Tooltip("Ateþlenecek LazerMermisi prefab'ý")]
    public LazerMermisi mermiPrefab; // Tip güvenliði: Sadece LazerMermisi takýlabilir

    [Tooltip("Merminin geminin tam burnundan çýkmasý için boþ alt obje")]
    public Transform namluNoktasi;

    [Tooltip("Ýki atýþ arasýndaki bekleme süresi (saniye)")]
    public float atisAraligi = 0.25f;

    // Kapsülleme: Bir sonraki atýþ zamaný dýþarýdan deðiþtirilemez
    private float _sonrakiAtisZamani;

    void Update()
    {
        // Space tuþuna basýlý tutulduðunda ve soðuma süresi dolduðunda ateþ et
        if (Input.GetKey(KeyCode.Space) && Time.time >= _sonrakiAtisZamani)
        {
            AtesEt();
            _sonrakiAtisZamani = Time.time + atisAraligi;
        }
    }

    // Kapsülleme: Mermi üretme ve yönlendirme detayý sýnýf içinde gizlidir
    private void AtesEt()
    {
        if (mermiPrefab == null) return;

        // Namlu noktasý atanmýþsa oradan, atanmamýþsa geminin merkezinden ateþle
        Vector3 cikisPozisyonu = namluNoktasi != null ? namluNoktasi.position : transform.position;

        // transform.rotation: Geminin o an burnunun baktýðý açýyý mermiye aktarýr
        Instantiate(mermiPrefab, cikisPozisyonu, transform.rotation);
    }

}
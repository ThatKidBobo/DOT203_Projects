using UnityEngine;

public class MermiTip03 : MermiPrototype
{
    [Header("Üçe Bölünme Ayarlarý")]
    [SerializeField] private float yayilmaAcisi = 20f;
    [SerializeField] private float bolunmeSuresi = 0.12f;

    private bool _bolunduMu;
    private float _zamanSayaci;

    public void BolunmusOlarakIsaretle()
    {
        _bolunduMu = true;
    }

    protected override void Update()
    {
        if (!_bolunduMu)
        {
            _zamanSayaci += Time.deltaTime;
            if (_zamanSayaci >= bolunmeSuresi)
            {
                UceBolun();
            }
        }

        base.Update();
    }

    protected override void HareketEt()
    {
        transform.position += transform.up * (mermiHizi * Time.deltaTime);
    }

    private void UceBolun()
    {
        _bolunduMu = true;

        AciliKlonOlustur(yayilmaAcisi);   // Sola açýlý (+Z)
        AciliKlonOlustur(-yayilmaAcisi);  // Saða açýlý (-Z)
    }

    private void AciliKlonOlustur(float zAcisi)
    {
        Quaternion yeniRotasyon = transform.rotation * Quaternion.Euler(0f, 0f, zAcisi);
        MermiTip03 klon = Clone(transform.position, yeniRotasyon) as MermiTip03;

        if (klon != null)
        {
            klon.BolunmusOlarakIsaretle();
        }
    }
}
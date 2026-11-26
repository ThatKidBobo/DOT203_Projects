using UnityEngine;

// Kalýtým: LazerMermisi de bir UzayCismi'dir (Yerçekimsiz ve hýz sýnýrlý fizik ata sýnýftan gelir)
public class LazerMermisi : UzayCismi
{
    [Header("Mermi Ayarlarý")]
    public float mermiHizi = 20f;
    public float yasamSuresi = 2f; // 2 saniye sonra ekrandan çýkmýþ olacaðý için yok edilir
    public int hasar = 10;

    protected override void Awake()
    {
        base.Awake(); // UzayCismi içindeki Rigidbody2D ve gravityScale = 0 ayarýný çalýþtýr

        maksimumHiz = mermiHizi; // Ata sýnýftaki hýz sýnýrýný mermi hýzýna eþitliyoruz
        _rb.linearDamping = 0f;  // Mermi uzayda hiç yavaþlamadan düz gitmeli
    }

    void Start()
    {
        // Mermi ateþlendiði an burnunun baktýðý yöne (transform.up) sabit hýzla fýrlar
        _rb.linearVelocity = transform.up * mermiHizi;

        // Bellek sýzýntýsýný önlemek için belirli süre sonra mermiyi sahneden temizle
        Destroy(gameObject, yasamSuresi);
    }

    // Tetikleyici (Trigger) çarpýþma kontrolü
    private void OnTriggerEnter2D(Collider2D carpanObje)
    {
        // Çarptýðý obje bir Meteor ise onu yok et ve mermiyi sil
        Meteor meteor = carpanObje.GetComponent<Meteor>();
        if (meteor != null)
        {
            Destroy(meteor.gameObject);
            Destroy(gameObject);
        }
    }
}

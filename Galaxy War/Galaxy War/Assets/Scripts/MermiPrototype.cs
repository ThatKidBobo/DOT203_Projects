using UnityEngine;

public abstract class MermiPrototype : MonoBehaviour, IPrototype<MermiPrototype>
{
    [Header("Temel Mermi Ayarlarý")]
    [SerializeField] protected float mermiHizi = 14f;
    [SerializeField] protected float ekranPayi = 1f;
    [SerializeField] protected int hasar = 1;
    [SerializeField] protected float yasamSuresi = 2.5f;

    protected float _minX;
    protected float _maxX;
    protected float _maxY;

    public int Hasar => hasar;
    public bool KullanildiMi { get; private set; }

    public virtual MermiPrototype Clone(Vector3 position, Quaternion rotation)
    {
        return Instantiate(this, position, rotation);
    }

    public void KullanildiOlarakIsaretle()
    {
        KullanildiMi = true;
    }

    protected virtual void Awake()
    {
        SinirlariHesapla();

        if (yasamSuresi > 0f)
        {
            Destroy(gameObject, yasamSuresi);
        }
    }

    protected void SinirlariHesapla()
    {
        Camera cam = Camera.main;
        float zMesafesi = Mathf.Abs(cam.transform.position.z - transform.position.z);

        Vector3 solAlt = cam.ViewportToWorldPoint(new Vector3(0f, 0f, zMesafesi));
        Vector3 sagUst = cam.ViewportToWorldPoint(new Vector3(1f, 1f, zMesafesi));

        _minX = solAlt.x - ekranPayi;
        _maxX = sagUst.x + ekranPayi;
        _maxY = sagUst.y + ekranPayi;
    }

    protected virtual void Update()
    {
        HareketEt();
        SinirKontrol();
    }

    protected abstract void HareketEt();

    protected void SinirKontrol()
    {
        if (transform.position.y > _maxY ||
            transform.position.x < _minX ||
            transform.position.x > _maxX)
        {
            Destroy(gameObject);
        }
    }
}
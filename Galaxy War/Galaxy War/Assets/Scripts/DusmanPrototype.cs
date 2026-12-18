using System;
using UnityEngine;

public class DusmanPrototype : MonoBehaviour, IPrototype<DusmanPrototype>
{
    public static event Action OnDusmanVuruldu;

    [Header("Düþman Özellikleri")]
    [SerializeField] private float hareketHizi = 3f;
    [SerializeField] private int can = 1;
    [SerializeField] private float ekranAltPayi = 1f;

    private float _minY;
    private bool _yokEdildi;

    public DusmanPrototype Clone(Vector3 position, Quaternion rotation)
    {
        return Instantiate(this, position, rotation);
    }

    private void Awake()
    {
        Camera cam = Camera.main;
        float zMesafesi = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector3 altOrta = cam.ViewportToWorldPoint(new Vector3(0.5f, 0f, zMesafesi));
        _minY = altOrta.y - ekranAltPayi;
    }

    private void Update()
    {
        transform.position += Vector3.down * (hareketHizi * Time.deltaTime);

        if (transform.position.y < _minY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out MermiPrototype mermi))
        {
            if (mermi.KullanildiMi) return;

            mermi.KullanildiOlarakIsaretle();
            Destroy(mermi.gameObject);
            HasarAl(mermi.Hasar);
        }
    }

    public void HasarAl(int miktar)
    {
        if (_yokEdildi) return;

        can -= miktar;
        if (can <= 0)
        {
            _yokEdildi = true;
            OnDusmanVuruldu?.Invoke();
            Destroy(gameObject);
        }
    }
}
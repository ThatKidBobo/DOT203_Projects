using UnityEngine;

[RequireComponent(typeof(CommandInvoker))]
[RequireComponent(typeof(SpriteRenderer))]
public class OyuncuKontrol : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    [SerializeField] private float hareketHizi = 8f;
    [SerializeField] private float kenarBoslugu = 0.5f;

    [Header("Ateþ ve Durum Ayarlarý")]
    [SerializeField] private Sprite oyuncuAtesDurumuSprite;
    [SerializeField] private float atesDurumuSuresi = 0.15f;
    [SerializeField] private GameObject mermiPrefab;
    [SerializeField] private Transform solNamlu;
    [SerializeField] private Transform sagNamlu;
    [SerializeField] private float atisAraligi = 0.25f;

    private CommandInvoker _invoker;
    private SpriteRenderer _spriteRenderer;
    private Sprite _oyuncuNormalDurumuSprite;
    private float _minX;
    private float _maxX;
    private float _sonAtisZamani;

    private void Awake()
    {
        _invoker = GetComponent<CommandInvoker>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        // Baþlangýçtaki oyuncu_normal_durumu görselini hafýzaya al
        _oyuncuNormalDurumuSprite = _spriteRenderer.sprite;

        EkranSinirlariniHesapla();
    }

    private void EkranSinirlariniHesapla()
    {
        Camera cam = Camera.main;
        float zMesafesi = Mathf.Abs(cam.transform.position.z - transform.position.z);

        Vector3 solAlt = cam.ViewportToWorldPoint(new Vector3(0, 0, zMesafesi));
        Vector3 sagAlt = cam.ViewportToWorldPoint(new Vector3(1, 0, zMesafesi));

        _minX = solAlt.x + kenarBoslugu;
        _maxX = sagAlt.x - kenarBoslugu;
    }

    private void Update()
    {
        // 1. Yatay Hareket Komutu
        float yatayGirdi = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(yatayGirdi) > 0.01f)
        {
            ICommand moveCmd = new MoveHorizontalCommand(
                transform,
                yatayGirdi,
                hareketHizi,
                Time.deltaTime,
                _minX,
                _maxX
            );

            _invoker.ExecuteCommand(moveCmd);
        }

        // 2. SPACE ile Çift Mermi Ateþleme ve Ateþ Durumuna Geçiþ Komutu
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= _sonAtisZamani + atisAraligi)
        {
            _sonAtisZamani = Time.time;

            ICommand fireCmd = new FireDualCommand(
                this,
                _spriteRenderer,
                _oyuncuNormalDurumuSprite,
                oyuncuAtesDurumuSprite,
                mermiPrefab,
                solNamlu,
                sagNamlu,
                atesDurumuSuresi
            );

            _invoker.ExecuteCommand(fireCmd);
        }
    }
}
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
    [SerializeField] private Transform solNamlu;
    [SerializeField] private Transform sagNamlu;
    [SerializeField] private float atisAraligi = 0.25f;

    [Header("Mermi Prototipleri")]
    [SerializeField] private MermiPrototype mermiTip01Prototipi;
    [SerializeField] private MermiPrototype mermiTip02Prototipi;
    [SerializeField] private MermiPrototype mermiTip03Prototipi;

    private CommandInvoker _invoker;
    private SpriteRenderer _spriteRenderer;
    private Sprite _oyuncuNormalDurumuSprite;
    private MermiPrototype _aktifMermiPrototipi;
    private int _vurulanDusmanSayisi;
    private float _minX;
    private float _maxX;
    private float _sonAtisZamani;

    private void Awake()
    {
        _invoker = GetComponent<CommandInvoker>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _oyuncuNormalDurumuSprite = _spriteRenderer.sprite;
        _aktifMermiPrototipi = mermiTip01Prototipi;

        EkranSinirlariniHesapla();
    }

    private void OnEnable()
    {
        DusmanPrototype.OnDusmanVuruldu += DusmanVurulduIsle;
    }

    private void OnDisable()
    {
        DusmanPrototype.OnDusmanVuruldu -= DusmanVurulduIsle;
    }

    private void DusmanVurulduIsle()
    {
        _vurulanDusmanSayisi++;
        Debug.Log($"Vurulan düþman sayýsý: {_vurulanDusmanSayisi}");

        if (_vurulanDusmanSayisi >= 5 && mermiTip03Prototipi != null)
        {
            _aktifMermiPrototipi = mermiTip03Prototipi;
        }
        else if (_vurulanDusmanSayisi >= 2 && mermiTip02Prototipi != null)
        {
            _aktifMermiPrototipi = mermiTip02Prototipi;
        }
        else
        {
            _aktifMermiPrototipi = mermiTip01Prototipi;
        }
    }

    private void EkranSinirlariniHesapla()
    {
        Camera cam = Camera.main;
        float zMesafesi = Mathf.Abs(cam.transform.position.z - transform.position.z);

        Vector3 solAlt = cam.ViewportToWorldPoint(new Vector3(0f, 0f, zMesafesi));
        Vector3 sagAlt = cam.ViewportToWorldPoint(new Vector3(1f, 0f, zMesafesi));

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

        // 2. SPACE ile Çift Mermi (Aktif Prototipten Klonlama) ve Ateþ Durumu
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= _sonAtisZamani + atisAraligi)
        {
            _sonAtisZamani = Time.time;

            ICommand fireCmd = new FireDualCommand(
                this,
                _spriteRenderer,
                _oyuncuNormalDurumuSprite,
                oyuncuAtesDurumuSprite,
                _aktifMermiPrototipi,
                solNamlu,
                sagNamlu,
                atesDurumuSuresi
            );

            _invoker.ExecuteCommand(fireCmd);
        }
    }
}
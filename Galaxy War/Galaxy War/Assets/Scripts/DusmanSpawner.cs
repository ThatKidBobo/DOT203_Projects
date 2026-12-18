using System.Collections;
using UnityEngine;

public class DusmanSpawner : MonoBehaviour
{
    [Header("Düþman Prototipleri (tip_01, 02, 03)")]
    [SerializeField] private DusmanPrototype[] dusmanPrototipleri;

    [Header("Rastgele Spawn Süre Aralýðý (Saniye)")]
    [SerializeField] private float minSpawnSuresi = 1.0f;
    [SerializeField] private float maxSpawnSuresi = 2.5f;

    [Header("Konum Ayarlarý")]
    [SerializeField] private float kenarBoslugu = 0.6f;
    [SerializeField] private float ekranUstPayi = 0.5f;

    private float _minX;
    private float _maxX;
    private float _spawnY;

    private void Awake()
    {
        SinirlariHesapla();
    }

    private void Start()
    {
        StartCoroutine(SpawnDongusu());
    }

    private void SinirlariHesapla()
    {
        Camera cam = Camera.main;
        float zMesafesi = Mathf.Abs(cam.transform.position.z - transform.position.z);

        Vector3 solUst = cam.ViewportToWorldPoint(new Vector3(0f, 1f, zMesafesi));
        Vector3 sagUst = cam.ViewportToWorldPoint(new Vector3(1f, 1f, zMesafesi));

        _minX = solUst.x + kenarBoslugu;
        _maxX = sagUst.x - kenarBoslugu;
        _spawnY = solUst.y + ekranUstPayi;
    }

    private IEnumerator SpawnDongusu()
    {
        while (true)
        {
            float beklemeSuresi = Random.Range(minSpawnSuresi, maxSpawnSuresi);
            yield return new WaitForSeconds(beklemeSuresi);

            if (dusmanPrototipleri == null || dusmanPrototipleri.Length == 0)
                continue;

            int rastgeleIndex = Random.Range(0, dusmanPrototipleri.Length);
            DusmanPrototype secilenPrototip = dusmanPrototipleri[rastgeleIndex];

            if (secilenPrototip == null)
                continue;

            float rastgeleX = Random.Range(_minX, _maxX);
            Vector3 spawnPozisyonu = new Vector3(rastgeleX, _spawnY, transform.position.z);

            // Prototype Pattern: Doðrudan Instantiate yerine prototipin Clone metodu çaðrýlýr
            secilenPrototip.Clone(spawnPozisyonu, Quaternion.identity);
        }
    }
}
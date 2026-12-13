using System.Collections;
using UnityEngine;

public class FireDualCommand : ICommand
{
    private readonly MonoBehaviour _coroutineRunner;
    private readonly SpriteRenderer _spriteRenderer;
    private readonly Sprite _normalSprite;
    private readonly Sprite _atesSprite;
    private readonly GameObject _mermiPrefab;
    private readonly Transform _solNamlu;
    private readonly Transform _sagNamlu;
    private readonly float _atesDurumuSuresi;

    public FireDualCommand(
        MonoBehaviour coroutineRunner,
        SpriteRenderer spriteRenderer,
        Sprite normalSprite,
        Sprite atesSprite,
        GameObject mermiPrefab,
        Transform solNamlu,
        Transform sagNamlu,
        float atesDurumuSuresi)
    {
        _coroutineRunner = coroutineRunner;
        _spriteRenderer = spriteRenderer;
        _normalSprite = normalSprite;
        _atesSprite = atesSprite;
        _mermiPrefab = mermiPrefab;
        _solNamlu = solNamlu;
        _sagNamlu = sagNamlu;
        _atesDurumuSuresi = atesDurumuSuresi;
    }

    public void Execute()
    {
        // 1. Sað ve sol namlulardan 2 adet mermi oluþtur
        if (_mermiPrefab != null && _solNamlu != null && _sagNamlu != null)
        {
            Object.Instantiate(_mermiPrefab, _solNamlu.position, Quaternion.identity);
            Object.Instantiate(_mermiPrefab, _sagNamlu.position, Quaternion.identity);
        }

        // 2. Oyuncuyu ateþ durumuna geçir ve kýsa süre sonra normal duruma döndür
        if (_spriteRenderer != null && _atesSprite != null)
        {
            _coroutineRunner.StopAllCoroutines();
            _coroutineRunner.StartCoroutine(AtesDurumuGecisi());
        }
    }

    private IEnumerator AtesDurumuGecisi()
    {
        _spriteRenderer.sprite = _atesSprite;
        yield return new WaitForSeconds(_atesDurumuSuresi);
        _spriteRenderer.sprite = _normalSprite;
    }
}
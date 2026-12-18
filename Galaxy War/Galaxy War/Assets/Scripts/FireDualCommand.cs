using System.Collections;
using UnityEngine;

public class FireDualCommand : ICommand
{
    private readonly MonoBehaviour _coroutineRunner;
    private readonly SpriteRenderer _spriteRenderer;
    private readonly Sprite _normalSprite;
    private readonly Sprite _atesSprite;
    private readonly MermiPrototype _mermiPrototipi;
    private readonly Transform _solNamlu;
    private readonly Transform _sagNamlu;
    private readonly float _atesDurumuSuresi;

    public FireDualCommand(
        MonoBehaviour coroutineRunner,
        SpriteRenderer spriteRenderer,
        Sprite normalSprite,
        Sprite atesSprite,
        MermiPrototype mermiPrototipi,
        Transform solNamlu,
        Transform sagNamlu,
        float atesDurumuSuresi)
    {
        _coroutineRunner = coroutineRunner;
        _spriteRenderer = spriteRenderer;
        _normalSprite = normalSprite;
        _atesSprite = atesSprite;
        _mermiPrototipi = mermiPrototipi;
        _solNamlu = solNamlu;
        _sagNamlu = sagNamlu;
        _atesDurumuSuresi = atesDurumuSuresi;
    }

    public void Execute()
    {
        if (_mermiPrototipi != null && _solNamlu != null && _sagNamlu != null)
        {
            _mermiPrototipi.Clone(_solNamlu.position, Quaternion.identity);
            _mermiPrototipi.Clone(_sagNamlu.position, Quaternion.identity);
        }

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
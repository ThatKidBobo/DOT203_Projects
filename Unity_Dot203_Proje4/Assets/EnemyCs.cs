using UnityEngine;

public class EnemyCs : MonoBehaviour
{
    private int _can = 100;
    private int _toplamDusman = 0;

    public int DusmanSayisi { get => _toplamDusman; }

    public int Can
    {
        get => _can;
        set => _can = value > 0 ? value : 0;
    }

    public bool OlduMu => _can < 0;
    void Start()
    {
        Silah kusan = new Silah();

        kusan.adi = "Kemal";

        Debug.Log(kusan.adi);
        Debug.Log(kusan.SilahAdi());
    }

    private void Update()
    {
        Debug.Log(DusmanSayisi);
    }

    void OnEnable() => _toplamDusman++;
    void OnDisable() => _toplamDusman--;
}

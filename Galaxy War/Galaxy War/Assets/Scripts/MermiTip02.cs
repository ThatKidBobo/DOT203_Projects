using UnityEngine;

public class MermiTip02 : MermiPrototype
{
    [Header("Zig-Zag Ayarlarý")]
    [SerializeField] private float zigzagGenisligi = 0.6f;
    [SerializeField] private float zigzagFrekansi = 14f;

    private float _baslangicX;
    private float _gecenSure;

    private void Start()
    {
        _baslangicX = transform.position.x;
    }

    protected override void HareketEt()
    {
        _gecenSure += Time.deltaTime;

        float yeniY = transform.position.y + (mermiHizi * Time.deltaTime);
        float yeniX = _baslangicX + Mathf.Sin(_gecenSure * zigzagFrekansi) * zigzagGenisligi;

        transform.position = new Vector3(yeniX, yeniY, transform.position.z);
    }
}
using UnityEngine;

public class MermiTip01 : MermiPrototype
{
    protected override void HareketEt()
    {
        transform.position += transform.up * (mermiHizi * Time.deltaTime);
    }
}
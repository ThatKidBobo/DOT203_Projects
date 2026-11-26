using Unity.VisualScripting;
using UnityEngine;

public class GemiKontrol : UzayCismi
{
    [Header("Gemi Ýtici Ayarlarý")]

    public float iticiGucu = 10f;

    protected Vector2 _girdiYonu;

    protected virtual void Update()
    {
        float yatay = Input.GetAxis("Horizontal");
        float dikey = Input.GetAxis("Vertical");
        _girdiYonu = new Vector2(yatay, dikey);
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        iticiUygula();
    }

    protected void iticiUygula()
    {
        if (_girdiYonu != Vector2.zero)
        {
            _rb.AddForce(_girdiYonu * iticiGucu);
        }
    }
}

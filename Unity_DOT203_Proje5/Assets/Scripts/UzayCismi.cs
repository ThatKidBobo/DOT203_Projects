using UnityEngine;

[RequireComponent (typeof(Rigidbody2D))]
public abstract class UzayCismi : MonoBehaviour
{
    [Header("Temel Fizik Ayarlarý")]

    public float maksimumHiz = 12f;
    protected Rigidbody2D _rb;

    protected virtual void Awake()
    { 
       _rb = GetComponent<Rigidbody2D>();
       _rb.gravityScale = 0f;
    }

    protected virtual void FixedUpdate()
    {
        HiziSifirla();
    }

    protected void HiziSifirla()
    {
        if (_rb.linearVelocity.magnitude > maksimumHiz)
        {
            _rb.linearVelocity = _rb.linearVelocity.normalized * maksimumHiz;
        }
    }
}

using UnityEngine;

public class YonluGemiKontrol : GemiKontrol
{
    [Header("Dönüþ Ayarlarý")]
    [Tooltip("Geminin hareket yönüne ne kadar yumuþak döneceði")]
    public float donusHizi = 10f;

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        HareketYonuneDon();
    }

    private void HareketYonuneDon()
    {
        Vector2 mevcutHiz = _rb.linearVelocity;

        if (mevcutHiz.sqrMagnitude > 0.05f)
        {
            float hedefAci = Mathf.Atan2(mevcutHiz.y, mevcutHiz.x) * Mathf.Rad2Deg - 90f;

            float yumusakAci = Mathf.LerpAngle(_rb.rotation, hedefAci, donusHizi * Time.fixedDeltaTime);

            _rb.MoveRotation(yumusakAci);
        }
    }
}
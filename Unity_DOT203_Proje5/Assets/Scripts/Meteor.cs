using UnityEngine;

public class Meteor : UzayCismi
{
    public float firlatmaHizi = 5f;
    public float donmeHizi = 50f;

    void Start()
    {
        _rb.linearDamping = 0f;
        _rb.angularDamping = 0f;
        _rb.AddTorque(Random.Range(-donmeHizi, donmeHizi));
        GemiyeDogruGit();
    }

    private void GemiyeDogruGit()
    {
        GemiKontrol hedefGemi = FindFirstObjectByType<GemiKontrol>();
        Vector2 hareketYonu;

        if (hedefGemi != null)
        {
            hareketYonu = (hedefGemi.transform.position - transform.position).normalized;
        }
        else
        {
            hareketYonu = Random.insideUnitCircle.normalized;
        }
        _rb.linearVelocity = hareketYonu * firlatmaHizi;
    }
}
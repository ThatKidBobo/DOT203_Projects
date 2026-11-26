using UnityEngine;

public class MeteorUretici : MonoBehaviour
{
    public Meteor meteorPrefab;
    public float uretimAraligi = 2f;
    public float dogusMesafesi = 12f;
    void Start()
    {
        InvokeRepeating(nameof(MeteorOlustur), 1f, uretimAraligi);
    }

    // Update is called once per frame
    private void MeteorOlustur()
    {
        if (meteorPrefab == null) return;
        Vector2 rastgeleYon = Random.insideUnitCircle.normalized;
        Vector3 dogusPozisyonu = (Vector3)(rastgeleYon * dogusMesafesi);
        Instantiate(meteorPrefab, dogusPozisyonu, Quaternion.identity);
    }
}

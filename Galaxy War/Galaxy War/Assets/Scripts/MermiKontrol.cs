using UnityEngine;

public class MermiKontrol : MonoBehaviour
{
    [SerializeField] private float mermiHizi = 14f;
    [SerializeField] private float ekranUstPayi = 1f;

    private float _maxY;

    private void Awake()
    {
        Camera cam = Camera.main;
        float zMesafesi = Mathf.Abs(cam.transform.position.z - transform.position.z);
        _maxY = cam.ViewportToWorldPoint(new Vector3(0.5f, 1f, zMesafesi)).y + ekranUstPayi;
    }

    private void Update()
    {
        transform.position += Vector3.up * (mermiHizi * Time.deltaTime);

        if (transform.position.y > _maxY)
        {
            Destroy(gameObject);
        }
    }
}
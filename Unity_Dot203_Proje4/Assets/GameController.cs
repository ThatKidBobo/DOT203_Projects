using UnityEngine;
using System.Collections;
using System.Threading;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameObject enemy;

    private float timer = 0f;
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 3)
        {
            Vector2 konum = (Vector2)transform.position + (Random.insideUnitCircle * 3f);
            Instantiate(enemy, konum, Quaternion.identity);
            timer = 0f;
        }
    }
}

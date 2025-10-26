using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float interval = 7f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            Instantiate(obstaclePrefab, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(interval);
        }
    }
}

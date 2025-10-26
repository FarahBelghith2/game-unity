using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;         // Le prefab de pièce à instancier
    public Transform spawnPoint;          // L'endroit où les pièces apparaissent
    public float spawnInterval = 3f;      // Temps entre chaque pièce

    private void Start()
    {
        StartCoroutine(SpawnCoins());
    }

    IEnumerator SpawnCoins()
    {
        while (true)
        {
            Instantiate(coinPrefab, spawnPoint.position, Quaternion.identity);
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}

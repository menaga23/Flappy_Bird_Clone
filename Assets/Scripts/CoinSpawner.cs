using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public float spawnRate = 3f;
    public float heightRange = 2f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            timer = 0;
            float randomY = Random.Range(-heightRange, heightRange);
            Instantiate(coinPrefab, new Vector3(10f, randomY, 0f), Quaternion.identity);
        }
    }
}
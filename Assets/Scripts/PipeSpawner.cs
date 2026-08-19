using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 2f;
    public float heightRange = 2f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        // Spawn faster as score increases, but never faster than every 1 second
        float currentSpawnRate = Mathf.Max(1f, spawnRate - (ScoreManager.score * 0.03f));

        if (timer >= currentSpawnRate)
        {
            timer = 0;
            float randomY = Random.Range(-heightRange, heightRange);
            Instantiate(pipePrefab, new Vector3(10f, randomY, 0f), Quaternion.identity);
        }
    }
}
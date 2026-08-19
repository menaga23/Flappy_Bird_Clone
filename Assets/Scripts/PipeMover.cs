using UnityEngine;

public class PipeMover : MonoBehaviour
{
    public float speed = 3f;

    void Start()
    {
        // Increase speed based on current score
        speed = 3f + (ScoreManager.score * 0.15f);

        StartCoroutine(SpawnWobble());
    }

    System.Collections.IEnumerator SpawnWobble()
    {
        Vector3 targetScale = transform.localScale;
        transform.localScale = Vector3.zero;

        float duration = 0.25f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, t);
            yield return null;
        }

        transform.localScale = targetScale;
    }

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Destroy pipe once it goes off-screen
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
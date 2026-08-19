using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public int bonusPoints = 5;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bird"))
        {
            FindObjectOfType<ScoreManager>().AddBonusPoints(bonusPoints);
            Destroy(gameObject);
        }
    }

    void Update()
    {
        transform.position += Vector3.left * 3f * Time.deltaTime;

        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
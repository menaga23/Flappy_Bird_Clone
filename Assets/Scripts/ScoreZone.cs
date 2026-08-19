using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private bool scored = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!scored && other.CompareTag("Bird"))
        {
            scored = true;
            FindObjectOfType<ScoreManager>().AddPoint();
        }
    }
}
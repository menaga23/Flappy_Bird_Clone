using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float flapForce = 5f;
    private Rigidbody2D rb;
    private Vector3 startScreenBasePos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startScreenBasePos = transform.position;

        // Apply selected color
        if (PlayerPrefs.HasKey("BirdColorR"))
        {
            float r = PlayerPrefs.GetFloat("BirdColorR");
            float g = PlayerPrefs.GetFloat("BirdColorG");
            float b = PlayerPrefs.GetFloat("BirdColorB");
            GetComponent<SpriteRenderer>().color = new Color(r, g, b);
        }
    }

    void Update()
    {
        if (!GameManager.instance.hasStarted)
        {
            // Idle bob while waiting on Start screen
            float bobY = Mathf.Sin(Time.unscaledTime * 2f) * 0.2f;
            transform.position = startScreenBasePos + new Vector3(0, bobY, 0);
        }

        if (GameManager.instance.hasStarted && !GameManager.instance.isGameOver && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)))
        {
            rb.linearVelocity = Vector2.up * flapForce;
            StopAllCoroutines();
            StartCoroutine(FlapSquash());
        }

        // Tilt bird based on vertical speed (rotation animation)
        if (GameManager.instance.hasStarted)
        {
            float tilt = Mathf.Clamp(rb.linearVelocity.y * 6f, -45f, 45f);
            transform.rotation = Quaternion.Euler(0, 0, tilt);
        }
    }

    System.Collections.IEnumerator FlapSquash()
    {
        Vector3 squashScale = new Vector3(0.8f, 1.3f, 1f);
        Vector3 normalScale = Vector3.one;

        transform.localScale = squashScale;

        float duration = 0.15f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(squashScale, normalScale, elapsed / duration);
            yield return null;
        }

        transform.localScale = normalScale;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pipe") || collision.gameObject.CompareTag("Ground"))
        {
            GameManager.instance.GameOver();
        }
    }
}
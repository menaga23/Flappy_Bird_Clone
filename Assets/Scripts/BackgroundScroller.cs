using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float scrollSpeed = 0.5f;
    public float resetPositionX = 20f; // how far right before looping back
    private float startPosX;

    void Start()
    {
        startPosX = transform.position.x;
    }

    void Update()
    {
        transform.position += Vector3.left * scrollSpeed * Time.deltaTime;

        if (transform.position.x < -resetPositionX)
        {
            float offset = resetPositionX * 2f;
            transform.position += new Vector3(offset, 0, 0);
        }
    }
}
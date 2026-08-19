using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPunch : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = originalScale * 0.9f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(BounceBack());
    }

    System.Collections.IEnumerator BounceBack()
    {
        float duration = 0.15f;
        float elapsed = 0f;
        Vector3 start = transform.localScale;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(start, originalScale, elapsed / duration);
            yield return null;
        }
        transform.localScale = originalScale;
    }
}
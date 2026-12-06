
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ZenRippleEffect : MonoBehaviour
{
    public float duration = 0.6f;
    public float maxSize = 1800f;

    private Image rippleImage;
    private RectTransform rectTransform;

    void Awake()
    {
        rippleImage = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        gameObject.SetActive(false);
    }

    public void PlayRipple()
    {
        StopAllCoroutines();
        gameObject.SetActive(true);

        StartCoroutine(RippleAnimation());
    }

    IEnumerator RippleAnimation()
    {
        float elapsed = 0f;

        rectTransform.localScale = Vector3.zero;

        Color colour = rippleImage.color;
        colour.a = 0.7f;
        rippleImage.color = colour;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            rectTransform.localScale =
                Vector3.one * Mathf.Lerp(0f, maxSize / 100f, progress);

            colour.a = Mathf.Lerp(0.7f, 0f, progress);
            rippleImage.color = colour;

            yield return null;
        }

        gameObject.SetActive(false);
    }
}

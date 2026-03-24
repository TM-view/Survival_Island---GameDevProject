using UnityEngine;
using System.Collections;

public class FlashOnHit : MonoBehaviour
{
    public float flashDuration = 0.3f;
    public Color flashColor = Color.red;

    SpriteRenderer sr;
    Color originalColor;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            originalColor = sr.color;
    }

    public void Flash()
    {
        if (sr != null)
            StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        sr.color = flashColor;

        yield return new WaitForSeconds(flashDuration);
        
        sr.color = originalColor;
    }
}
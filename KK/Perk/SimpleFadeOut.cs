using UnityEngine;

public class SimpleFadeOut : MonoBehaviour
{
    public float fadeDuration = 1.0f; // ลองเพิ่มเป็น 1 วินาทีเพื่อเช็คก่อน
    private SpriteRenderer spriteRenderer;
    private float elapsedTime = 0;

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        // --- Debug: เช็คว่าเจอ Sprite ไหม ---
        if (spriteRenderer == null) Debug.LogError("ระเบิดหา SpriteRenderer ไม่เจอ!");
    }

    void Update()
    {
        if (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float percent = elapsedTime / fadeDuration;

            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                // ปรับให้จางลง (1 คือทึบแสง, 0 คือหายไป)
                color.a = Mathf.Clamp01(1f - percent); 
                spriteRenderer.color = color;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
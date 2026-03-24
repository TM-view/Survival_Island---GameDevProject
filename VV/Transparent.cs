using UnityEngine;

public class Transparent : MonoBehaviour
{
    public GameObject parentObject;
    SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = parentObject.GetComponent<SpriteRenderer>();
    }
    void OnTriggerEnter2D(Collider2D target)
    {
        if (target.CompareTag("Player"))
        {
            Color color = spriteRenderer.color;
            color.a = 0.4f;
            spriteRenderer.color = color;
        }
    }

    void OnTriggerExit2D(Collider2D target)
    {
        if (target.CompareTag("Player"))
        {
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }
    }
}
